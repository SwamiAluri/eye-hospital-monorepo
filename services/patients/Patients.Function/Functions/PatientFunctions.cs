
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Patients.Function.Data;
using Patients.Function.Models;
using Patients.Function.Auth;
using System.Security.Claims;

namespace Patients.Function.Functions
{
    public class PatientFunctions
    {
        private readonly IDbContextFactory<PatientsDbContext> _dbContextFactory;
        private readonly ILogger _logger;

        private readonly IConfiguration _config;
        private readonly Services.AuditServiceClient _auditClient;
        public PatientFunctions(IDbContextFactory<PatientsDbContext> dbContextFactory, ILoggerFactory loggerFactory, IConfiguration config, Services.AuditServiceClient auditClient)
        {
            _dbContextFactory = dbContextFactory;
            _logger = loggerFactory.CreateLogger<PatientFunctions>();
            _config = config;
            _auditClient = auditClient;
        }

        [Function("CreatePatient")]
        [ServiceBusOutput("patient-events", Connection = "ServiceBusConnection")]
        public async Task<(HttpResponseData, Models.PatientEvent?)> CreatePatient(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "patients")] HttpRequestData req)
        {
            // JWT validation
            if (!req.Headers.TryGetValues("Authorization", out var authHeaders) || !authHeaders.Any())
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Missing Authorization header.");
                return (unauthorized, null);
            }
            var token = authHeaders.First().Replace("Bearer ", "");
            var principal = JwtAuthHelper.ValidateToken(token, _config);
            if (principal == null)
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Invalid or expired token.");
                return (unauthorized, null);
            }
            var role = JwtAuthHelper.GetRole(principal);
            var userId = JwtAuthHelper.GetUserId(principal);
            // Only staff/admin can create patients
            if (role != "admin" && role != "staff")
            {
                var forbidden = req.CreateResponse(System.Net.HttpStatusCode.Forbidden);
                await forbidden.WriteStringAsync("Only staff or admin can create patients.");
                return (forbidden, null);
            }
            var db = await _dbContextFactory.CreateDbContextAsync();
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var patient = JsonSerializer.Deserialize<Patient>(body);
            if (patient == null)
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid patient data.");
                return (badResponse, null);
            }
            // Validation
            if (string.IsNullOrWhiteSpace(patient.Email) || !System.Text.RegularExpressions.Regex.IsMatch(patient.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid email format.");
                return (badResponse, null);
            }
            if (!string.IsNullOrWhiteSpace(patient.Mobile) && !System.Text.RegularExpressions.Regex.IsMatch(patient.Mobile, @"^\+?[1-9]\d{1,14}$"))
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid phone format. Must include country code.");
                return (badResponse, null);
            }
            if (patient.DOB >= DateTime.UtcNow.Date)
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("DOB must be in the past.");
                return (badResponse, null);
            }
            patient.PatientId = Guid.NewGuid();
            patient.CreatedAt = DateTime.UtcNow;
            patient.UpdatedAt = DateTime.UtcNow;
            // TODO: Generate MRN sequence here
            db.Patients.Add(patient);
            await db.SaveChangesAsync();
            // Publish PatientCreated event
            var patientEvent = new Models.PatientEvent
            {
                PatientId = patient.PatientId,
                MRN = patient.MRN,
                UpdatedFields = new System.Collections.Generic.List<string> { "all" },
                Timestamp = DateTime.UtcNow,
                EventType = "PatientCreated"
            };
            var response = req.CreateResponse(System.Net.HttpStatusCode.Created);
            await response.WriteAsJsonAsync(patient);
            return (response, patientEvent);
        }

        [Function("GetPatient")]
        public async Task<HttpResponseData> GetPatient(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "patients/{id:guid}")] HttpRequestData req,
            Guid id)
        {
            // JWT validation
            if (!req.Headers.TryGetValues("Authorization", out var authHeaders) || !authHeaders.Any())
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Missing Authorization header.");
                return unauthorized;
            }
            var token = authHeaders.First().Replace("Bearer ", "");
            var principal = JwtAuthHelper.ValidateToken(token, _config);
            if (principal == null)
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Invalid or expired token.");
                return unauthorized;
            }
            var role = JwtAuthHelper.GetRole(principal);
            var userId = JwtAuthHelper.GetUserId(principal);
            var db = await _dbContextFactory.CreateDbContextAsync();
            var patient = await db.Patients.FindAsync(id);
            if (patient == null)
            {
                var notFound = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Patient not found.");
                return notFound;
            }
            // Only allow patient to view their own record, or staff/admin to view any
            if (role == "patient" && userId != patient.PatientId.ToString())
            {
                var forbidden = req.CreateResponse(System.Net.HttpStatusCode.Forbidden);
                await forbidden.WriteStringAsync("Patients can only view their own record.");
                return forbidden;
            }
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(patient);
            return response;
        }

        [Function("UpdatePatient")]
        [ServiceBusOutput("patient-events", Connection = "ServiceBusConnection")]
        public async Task<(HttpResponseData, Models.PatientEvent?)> UpdatePatient(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "patients/{id:guid}")] HttpRequestData req,
            Guid id)
        {
            // JWT validation
            if (!req.Headers.TryGetValues("Authorization", out var authHeaders) || !authHeaders.Any())
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Missing Authorization header.");
                return (unauthorized, null);
            }
            var token = authHeaders.First().Replace("Bearer ", "");
            var principal = JwtAuthHelper.ValidateToken(token, _config);
            if (principal == null)
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Invalid or expired token.");
                return (unauthorized, null);
            }
            var role = JwtAuthHelper.GetRole(principal);
            var userId = JwtAuthHelper.GetUserId(principal);
            var db = await _dbContextFactory.CreateDbContextAsync();
            var patient = await db.Patients.FindAsync(id);
            if (patient == null)
            {
                var notFound = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Patient not found.");
                return (notFound, null);
            }
            // Only allow patient to update their own record, or staff/admin to update any
            if (role == "patient" && userId != patient.PatientId.ToString())
            {
                var forbidden = req.CreateResponse(System.Net.HttpStatusCode.Forbidden);
                await forbidden.WriteStringAsync("Patients can only update their own record.");
                return (forbidden, null);
            }
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var updated = JsonSerializer.Deserialize<Patient>(body);
            if (updated == null)
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid patient data.");
                return (badResponse, null);
            }
            // Validation
            if (string.IsNullOrWhiteSpace(updated.Email) || !System.Text.RegularExpressions.Regex.IsMatch(updated.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid email format.");
                return (badResponse, null);
            }
            if (!string.IsNullOrWhiteSpace(updated.Mobile) && !System.Text.RegularExpressions.Regex.IsMatch(updated.Mobile, @"^\+?[1-9]\d{1,14}$"))
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid phone format. Must include country code.");
                return (badResponse, null);
            }
            if (updated.DOB >= DateTime.UtcNow.Date)
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("DOB must be in the past.");
                return (badResponse, null);
            }
            // Audit before/after
            var updatedFields = new System.Collections.Generic.List<string>();
            async Task AuditFieldAsync(string field, string? oldValue, string? newValue)
            {
                if (oldValue != newValue)
                {
                    updatedFields.Add(field);
                    await _auditClient.LogChangeAsync(new Models.AuditLogRequest
                    {
                        PatientId = patient.PatientId,
                        Field = field,
                        OldValue = oldValue,
                        NewValue = newValue,
                        UserId = userId ?? "unknown",
                        Timestamp = DateTime.UtcNow
                    });
                }
            }
            await AuditFieldAsync("Name", patient.Name, updated.Name);
            await AuditFieldAsync("DOB", patient.DOB.ToString("yyyy-MM-dd"), updated.DOB.ToString("yyyy-MM-dd"));
            await AuditFieldAsync("Gender", patient.Gender, updated.Gender);
            await AuditFieldAsync("Email", patient.Email, updated.Email);
            await AuditFieldAsync("Mobile", patient.Mobile, updated.Mobile);
            await AuditFieldAsync("Address", patient.Address?.ToString(), updated.Address?.ToString());
            await AuditFieldAsync("LanguagePreference", patient.LanguagePreference, updated.LanguagePreference);
            await AuditFieldAsync("AccessibilitySettings", patient.AccessibilitySettings?.ToString(), updated.AccessibilitySettings?.ToString());
            // Update fields
            patient.Name = updated.Name;
            patient.DOB = updated.DOB;
            patient.Gender = updated.Gender;
            patient.Email = updated.Email;
            patient.Mobile = updated.Mobile;
            patient.Address = updated.Address;
            patient.LanguagePreference = updated.LanguagePreference;
            patient.AccessibilitySettings = updated.AccessibilitySettings;
            patient.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            // Publish PatientUpdated event
            var patientEvent = new Models.PatientEvent
            {
                PatientId = patient.PatientId,
                MRN = patient.MRN,
                UpdatedFields = updatedFields,
                Timestamp = DateTime.UtcNow,
                EventType = "PatientUpdated"
            };
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(patient);
            return (response, patientEvent);
        }

        [Function("UpdatePatientLanguage")]
        [ServiceBusOutput("patient-events", Connection = "ServiceBusConnection")]
        public async Task<(HttpResponseData, Models.PatientEvent?)> UpdatePatientLanguage(
            [HttpTrigger(AuthorizationLevel.Function, "patch", Route = "patients/{id:guid}/language")] HttpRequestData req,
            Guid id)
        {
            // JWT validation
            if (!req.Headers.TryGetValues("Authorization", out var authHeaders) || !authHeaders.Any())
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Missing Authorization header.");
                return (unauthorized, null);
            }
            var token = authHeaders.First().Replace("Bearer ", "");
            var principal = JwtAuthHelper.ValidateToken(token, _config);
            if (principal == null)
            {
                var unauthorized = req.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
                await unauthorized.WriteStringAsync("Invalid or expired token.");
                return (unauthorized, null);
            }
            var role = JwtAuthHelper.GetRole(principal);
            var userId = JwtAuthHelper.GetUserId(principal);
            var db = await _dbContextFactory.CreateDbContextAsync();
            var patient = await db.Patients.FindAsync(id);
            if (patient == null)
            {
                var notFound = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("Patient not found.");
                return (notFound, null);
            }
            // Only allow patient to update their own language, or staff/admin to update any
            if (role == "patient" && userId != patient.PatientId.ToString())
            {
                var forbidden = req.CreateResponse(System.Net.HttpStatusCode.Forbidden);
                await forbidden.WriteStringAsync("Patients can only update their own record.");
                return (forbidden, null);
            }
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("language_preference", out var langProp))
            {
                var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Missing language_preference field.");
                return (badResponse, null);
            }
            var oldLang = patient.LanguagePreference;
            var newLang = langProp.GetString();
            if (oldLang != newLang)
            {
                await _auditClient.LogChangeAsync(new Models.AuditLogRequest
                {
                    PatientId = patient.PatientId,
                    Field = "LanguagePreference",
                    OldValue = oldLang,
                    NewValue = newLang,
                    UserId = userId ?? "unknown",
                    Timestamp = DateTime.UtcNow
                });
            }
            patient.LanguagePreference = newLang;
            patient.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            // Publish PatientUpdated event
            var patientEvent = new Models.PatientEvent
            {
                PatientId = patient.PatientId,
                MRN = patient.MRN,
                UpdatedFields = new System.Collections.Generic.List<string> { "LanguagePreference" },
                Timestamp = DateTime.UtcNow,
                EventType = "PatientUpdated"
            };
            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(patient);
            return (response, patientEvent);
        }
    }
}
