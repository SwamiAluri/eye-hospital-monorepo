// Audit ingestion and query endpoints (scaffold)
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Audit.Domain.Models;
using Audit.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Audit.Function
{
    [ApiController]
    [Route("/audit")]
    public class AuditController : ControllerBase
    {
        private readonly AuditDbContext _db;
        public AuditController(AuditDbContext db) => _db = db;

        // POST /audit
        [HttpPost]
        public async Task<IActionResult> Ingest([FromBody] AuditLog log)
        {
            // Validate minimal fields
            if (string.IsNullOrWhiteSpace(log.ActorRole) || string.IsNullOrWhiteSpace(log.EntityType) || string.IsNullOrWhiteSpace(log.Action))
                return BadRequest("Missing required fields: actor_role, entity_type, action");

            // Idempotency: check for duplicate by correlation_id if provided
            if (!string.IsNullOrEmpty(log.CorrelationId))
            {
                var existing = await _db.AuditLogs.FirstOrDefaultAsync(a => a.CorrelationId == log.CorrelationId);
                if (existing != null)
                    return Ok(new { audit_id = existing.AuditId, created_at = existing.CreatedAt });
            }

            // Set audit_id and created_at
            log.AuditId = Guid.NewGuid();
            log.CreatedAt = DateTimeOffset.UtcNow;

            // Immutability: never update/delete, only insert

            // Compute hash chain (simple example, not cryptographically strong)
            var prev = await _db.AuditLogs.OrderByDescending(a => a.CreatedAt).FirstOrDefaultAsync();
            log.PrevHash = prev?.Hash;
            var hashInput = $"{log.PrevHash}|{log.ActorId}|{log.Action}|{log.CreatedAt:o}";
            log.Hash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(hashInput)));

            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();

            // Eventing: publish AuditCreated event (fire-and-forget)
            _ = new AuditEventPublisher().PublishAuditCreatedAsync(new { log.AuditId, log.EntityType, log.Action, log.CreatedAt });

            return Ok(new { audit_id = log.AuditId, created_at = log.CreatedAt });
        }

        // GET /audit
        [HttpGet]
        public async Task<IActionResult> Query([FromQuery] string? patient_id, [FromQuery] string? entity_type, [FromQuery] string? actor_id, [FromQuery] string? actor_role, [FromQuery] string? action, [FromQuery] DateTimeOffset? date_from, [FromQuery] DateTimeOffset? date_to, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            // RBAC: get user role from context (stub, replace with real auth)
            var userRole = HttpContext.User.FindFirst("role")?.Value ?? "auditor"; // default to auditor for demo
            var userId = HttpContext.User.FindFirst("sub")?.Value;

            var query = _db.AuditLogs.AsQueryable();
            // Filtering
            if (!string.IsNullOrEmpty(patient_id))
                query = query.Where(a => a.PatientId.ToString() == patient_id);
            if (!string.IsNullOrEmpty(entity_type))
                query = query.Where(a => a.EntityType == entity_type);
            if (!string.IsNullOrEmpty(actor_id))
                query = query.Where(a => a.ActorId.ToString() == actor_id);
            if (!string.IsNullOrEmpty(actor_role))
                query = query.Where(a => a.ActorRole == actor_role);
            if (!string.IsNullOrEmpty(action))
                query = query.Where(a => a.Action == action);
            if (date_from.HasValue)
                query = query.Where(a => a.CreatedAt >= date_from);
            if (date_to.HasValue)
                query = query.Where(a => a.CreatedAt <= date_to);

            // RBAC enforcement
            if (userRole == "patient")
            {
                // Patients can only see their own logs
                if (Guid.TryParse(userId, out var uid))
                    query = query.Where(a => a.PatientId == uid || a.ActorId == uid);
                else
                    return Forbid();
            }
            else if (userRole == "staff")
            {
                // Staff see limited fields (filter or projection in real impl)
                // For demo, just allow
            }
            else if (userRole == "auditor" || userRole == "admin")
            {
                // Full access
            }
            else
            {
                return Forbid();
            }

            // Pagination & sorting
            var total = await query.CountAsync();
            var results = await query.OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return Ok(new { total, page, pageSize, results });
        }

        // GET /audit/{audit_id}
        [HttpGet("{audit_id}")]
        public async Task<IActionResult> GetById(Guid audit_id)
        {
            var log = await _db.AuditLogs.FindAsync(audit_id);
            if (log == null) return NotFound();
            return Ok(log);
        }

        // GET /audit/export
        [HttpGet("export")]
        public IActionResult Export(/* params */)
        {
            // RBAC: only auditor/admin can export
            var userRole = HttpContext.User.FindFirst("role")?.Value ?? "auditor";
            if (userRole != "auditor" && userRole != "admin")
                return Forbid();

            // TODO: Parse filters, columns, date range from query
            // For demo, just create a fake export job
            var exportJobId = Guid.NewGuid();
            // Log export action in audit ledger (async, fire-and-forget)
            _ = new AuditEventPublisher().PublishAuditCreatedAsync(new {
                AuditId = Guid.NewGuid(),
                EntityType = "export",
                Action = "export",
                CreatedAt = DateTimeOffset.UtcNow,
                Details = new { ExportJobId = exportJobId }
            });
            // TODO: Start background export job (Durable Functions, etc.)
            return Accepted(new { job_id = exportJobId });
        }
    }
}
