using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Consent.Function.Data;
using Consent.Function.Models;

using Microsoft.EntityFrameworkCore;
using Consent.Function.Auth;
using Consent.Function.Observability;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using System.Collections.Concurrent;

namespace Consent.Function.Functions
{
    public static class ConsentFunctions
    {

        // Add a static db context for demonstration (replace with DI in production)
        private static readonly ConsentDbContext _db = new ConsentDbContext(new DbContextOptionsBuilder<ConsentDbContext>()
            .UseNpgsql(Environment.GetEnvironmentVariable("ConsentDbConnectionString"))
            .Options);

        // For demo: simple in-memory rate limiter (per IP)
        private static readonly ConcurrentDictionary<string, (DateTime lastCall, int count)> _rateLimits = new();
        private const int RATE_LIMIT = 10; // max 10 requests
        private static readonly TimeSpan RATE_LIMIT_WINDOW = TimeSpan.FromMinutes(1);

        // Helper: Validate JWT and extract claims principal
        private static ClaimsPrincipal? GetPrincipal(HttpRequest req, out string? error)
        {
            error = null;
            var config = new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();
            var authHeader = req.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                error = "Missing or invalid Authorization header.";
                return null;
            }
            var token = authHeader.Substring("Bearer ".Length);
            var principal = JwtAuthHelper.ValidateToken(token, config);
            if (principal == null)
                error = "Invalid or expired token.";
            return principal;
        }

        // Helper: Rate limit by IP
        private static bool IsRateLimited(HttpRequest req, out string? error)
        {
            error = null;
            var ip = req.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var now = DateTime.UtcNow;
            var entry = _rateLimits.GetOrAdd(ip, _ => (now, 0));
            if (now - entry.lastCall > RATE_LIMIT_WINDOW)
            {
                _rateLimits[ip] = (now, 1);
                return false;
            }
            if (entry.count >= RATE_LIMIT)
            {
                error = "Rate limit exceeded. Try again later.";
                return true;
            }
            _rateLimits[ip] = (entry.lastCall, entry.count + 1);
            return false;
        }

        [FunctionName("GrantConsent")]
        public static async Task<IActionResult> GrantConsent(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "consents")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("GrantConsent endpoint called");
            if (IsRateLimited(req, out var rateError))
            {
                log.LogWarning("Rate limit hit for GrantConsent: {Error}", rateError);
                return new ContentResult { StatusCode = 429, Content = rateError };
            }

            var principal = GetPrincipal(req, out var error);
            if (principal == null)
            {
                log.LogWarning("Unauthorized GrantConsent attempt: {Error}", error);
                return new UnauthorizedObjectResult(error);
            }

            var role = JwtAuthHelper.GetRole(principal);
            if (role != "patient" && role != "admin")
            {
                log.LogWarning("Forbidden GrantConsent attempt by role: {Role}", role);
                return new ForbidResult();
            }

            var body = await new StreamReader(req.Body).ReadToEndAsync();
            ConsentLedger? input = null;
            try { input = JsonConvert.DeserializeObject<ConsentLedger>(body); }
            catch { log.LogWarning("Invalid input for GrantConsent"); return new BadRequestObjectResult("Invalid input"); }
            if (input == null || string.IsNullOrEmpty(input.PatientId) || string.IsNullOrEmpty(input.EntityType) || string.IsNullOrEmpty(input.PurposeOfUse))
            {
                log.LogWarning("Missing required fields for GrantConsent");
                return new BadRequestObjectResult("Missing required fields");
            }

            // Idempotency: dedupe by patient, entity, purpose, data_elements
            var dataElements = input.DataElements ?? new string[0];
            var existing = _db.Consents.FirstOrDefault(c =>
                c.PatientId == input.PatientId &&
                c.EntityType == input.EntityType &&
                c.EntityId == input.EntityId &&
                c.PurposeOfUse == input.PurposeOfUse &&
                c.Status == "granted" &&
                c.DataElements.Length == dataElements.Length &&
                c.DataElements.All(de => dataElements.Contains(de))
            );
            if (existing != null)
            {
                log.LogInformation("Idempotent grant: returning existing consent {ConsentId}", existing.ConsentId);
                return new OkObjectResult(existing);
            }

            input.ConsentId = Guid.NewGuid();
            input.Status = "granted";
            input.GrantedAt = DateTime.UtcNow;
            input.ActorId = JwtAuthHelper.GetUserId(principal);
            input.Provenance = req.HttpContext.Connection.RemoteIpAddress + ";" + req.Headers["User-Agent"].ToString();
            _db.Consents.Add(input);
            await _db.SaveChangesAsync();
            Metrics.IncrementGrantConsent();
            log.LogInformation("Consent granted: {ConsentId}", input.ConsentId);
            return new OkObjectResult(input);
        }

        [FunctionName("RevokeConsent")]
        public static async Task<IActionResult> RevokeConsent(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "consents/{consent_id}/revoke")] HttpRequest req,
            string consent_id,
            ILogger log)
        {
            log.LogInformation("RevokeConsent endpoint called");
            if (IsRateLimited(req, out var rateError))
            {
                log.LogWarning("Rate limit hit for RevokeConsent: {Error}", rateError);
                return new ContentResult { StatusCode = 429, Content = rateError };
            }

            var principal = GetPrincipal(req, out var error);
            if (principal == null)
            {
                log.LogWarning("Unauthorized RevokeConsent attempt: {Error}", error);
                return new UnauthorizedObjectResult(error);
            }

            var role = JwtAuthHelper.GetRole(principal);
            if (role != "patient" && role != "admin")
            {
                log.LogWarning("Forbidden RevokeConsent attempt by role: {Role}", role);
                return new ForbidResult();
            }

            var body = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic input = JsonConvert.DeserializeObject(body);
            string actorId = JwtAuthHelper.GetUserId(principal);
            string reason = input?.revoke_reason;
            var consent = await _db.Consents.FirstOrDefaultAsync(c => c.ConsentId == Guid.Parse(consent_id));
            if (consent == null)
            {
                log.LogWarning("Consent not found for revoke: {ConsentId}", consent_id);
                return new NotFoundResult();
            }
            // Only the original actor or admin can revoke
            if (role != "admin" && consent.ActorId != actorId)
            {
                log.LogWarning("Forbidden revoke attempt by actor {ActorId} for consent {ConsentId}", actorId, consent_id);
                return new ForbidResult();
            }
            consent.Status = "revoked";
            consent.RevokedAt = DateTime.UtcNow;
            consent.ActorId = actorId;
            consent.RevokeReason = reason;
            await _db.SaveChangesAsync();
            Metrics.IncrementRevokeConsent();
            log.LogInformation("Consent revoked: {ConsentId}", consent.ConsentId);
            return new OkObjectResult(consent);
        }

        [FunctionName("QueryConsents")]
        public static async Task<IActionResult> QueryConsents(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "consents")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("QueryConsents endpoint called");
            if (IsRateLimited(req, out var rateError))
            {
                log.LogWarning("Rate limit hit for QueryConsents: {Error}", rateError);
                return new ContentResult { StatusCode = 429, Content = rateError };
            }

            var principal = GetPrincipal(req, out var error);
            if (principal == null)
            {
                log.LogWarning("Unauthorized QueryConsents attempt: {Error}", error);
                return new UnauthorizedObjectResult(error);
            }

            var role = JwtAuthHelper.GetRole(principal);
            // Only admin or patient can query
            if (role != "admin" && role != "patient")
            {
                log.LogWarning("Forbidden QueryConsents attempt by role: {Role}", role);
                return new ForbidResult();
            }

            string patientId = req.Query["patient_id"];
            string entityType = req.Query["entity_type"];
            string status = req.Query["status"];
            var query = _db.Consents.AsQueryable();
            if (!string.IsNullOrEmpty(patientId))
                query = query.Where(c => c.PatientId == patientId);
            if (!string.IsNullOrEmpty(entityType))
                query = query.Where(c => c.EntityType == entityType);
            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);
            var results = await query.ToListAsync();
            Metrics.IncrementQueryConsent();
            log.LogInformation("QueryConsents returned {Count} results", results.Count);
            return new OkObjectResult(results);
        }

        [FunctionName("GetConsentById")]
        public static async Task<IActionResult> GetConsentById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "consents/{consent_id}")] HttpRequest req,
            string consent_id,
            ILogger log)
        {
            log.LogInformation("GetConsentById endpoint called");
            if (IsRateLimited(req, out var rateError))
            {
                log.LogWarning("Rate limit hit for GetConsentById: {Error}", rateError);
                return new ContentResult { StatusCode = 429, Content = rateError };
            }

            var principal = GetPrincipal(req, out var error);
            if (principal == null)
            {
                log.LogWarning("Unauthorized GetConsentById attempt: {Error}", error);
                return new UnauthorizedObjectResult(error);
            }

            var role = JwtAuthHelper.GetRole(principal);
            if (role != "admin" && role != "patient")
            {
                log.LogWarning("Forbidden GetConsentById attempt by role: {Role}", role);
                return new ForbidResult();
            }

            var consent = await _db.Consents.FirstOrDefaultAsync(c => c.ConsentId == Guid.Parse(consent_id));
            if (consent == null)
            {
                log.LogWarning("Consent not found for GetConsentById: {ConsentId}", consent_id);
                return new NotFoundResult();
            }
            log.LogInformation("Consent returned for GetConsentById: {ConsentId}", consent.ConsentId);
            return new OkObjectResult(consent);
        }

        [FunctionName("CheckConsent")]
        public static async Task<IActionResult> CheckConsent(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "consents/check")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("CheckConsent endpoint called");
            if (IsRateLimited(req, out var rateError))
            {
                log.LogWarning("Rate limit hit for CheckConsent: {Error}", rateError);
                return new ContentResult { StatusCode = 429, Content = rateError };
            }

            var principal = GetPrincipal(req, out var error);
            if (principal == null)
            {
                log.LogWarning("Unauthorized CheckConsent attempt: {Error}", error);
                return new UnauthorizedObjectResult(error);
            }

            var role = JwtAuthHelper.GetRole(principal);
            if (role != "admin" && role != "patient" && role != "hospital" && role != "hr")
            {
                log.LogWarning("Forbidden CheckConsent attempt by role: {Role}", role);
                return new ForbidResult();
            }

            var body = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic input = JsonConvert.DeserializeObject(body);
            string patientId = input?.patient_id;
            string entityType = input?.entity_type;
            string entityId = input?.entity_id;
            string dataElement = input?.data_element;
            string purposeOfUse = input?.purpose_of_use;
            if (string.IsNullOrEmpty(patientId) || string.IsNullOrEmpty(entityType) || string.IsNullOrEmpty(purposeOfUse))
            {
                log.LogWarning("Missing required fields for CheckConsent");
                return new BadRequestObjectResult("Missing required fields");
            }
            var consent = await _db.Consents.FirstOrDefaultAsync(c =>
                c.PatientId == patientId &&
                c.EntityType == entityType &&
                (string.IsNullOrEmpty(entityId) || c.EntityId == entityId) &&
                (string.IsNullOrEmpty(dataElement) || c.DataElements.Contains(dataElement)) &&
                c.PurposeOfUse == purposeOfUse &&
                c.Status == "granted"
            );
            Metrics.IncrementCheckConsent();
            if (consent != null)
            {
                log.LogInformation("Consent check allowed for patient {PatientId}, entity {EntityType}", patientId, entityType);
                return new OkObjectResult(new { allowed = true, matched_consent_id = consent.ConsentId });
            }
            else
            {
                log.LogInformation("Consent check denied for patient {PatientId}, entity {EntityType}", patientId, entityType);
                return new OkObjectResult(new { allowed = false, reason = "No active consent found" });
            }
        }
    }
}
