using System;
using System.Threading.Tasks;
using Consent.Function.Data;
using Consent.Function.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Azure.Messaging.ServiceBus;
using Newtonsoft.Json;

namespace Consent.Function.Services
{
    public class ConsentService
    {
        private readonly ConsentDbContext _db;
        private readonly ILogger<ConsentService> _logger;
        private readonly EventPublisher _eventPublisher;
        private readonly AuditServiceClient _auditClient;

        public ConsentService(ConsentDbContext db, ILogger<ConsentService> logger, EventPublisher eventPublisher, AuditServiceClient auditClient)
        {
            _db = db;
            _logger = logger;
            _eventPublisher = eventPublisher;
            _auditClient = auditClient;
        }

        public async Task<ConsentLedger> GrantConsentAsync(ConsentLedger consent)
        {
            consent.ConsentId = Guid.NewGuid();
            consent.Status = "granted";
            consent.GrantedAt = DateTime.UtcNow;
            _db.Consents.Add(consent);
            await _db.SaveChangesAsync();
            // Emit ConsentGranted event
            var evt = new
            {
                event_type = "ConsentGranted",
                patient_id = consent.PatientId,
                consent_id = consent.ConsentId,
                entity_type = consent.EntityType,
                data_elements = consent.DataElements,
                purpose_of_use = consent.PurposeOfUse,
                timestamp = consent.GrantedAt,
                actor_id = consent.ActorId,
                policy_version = consent.PolicyVersion
            };
            await _eventPublisher.PublishEventAsync(evt, "ConsentGranted");
            // Forward to audit-service
            await _auditClient.SendAuditLogAsync(new
            {
                action = "ConsentGranted",
                patient_id = consent.PatientId,
                consent_id = consent.ConsentId,
                entity_type = consent.EntityType,
                data_elements = consent.DataElements,
                purpose_of_use = consent.PurposeOfUse,
                timestamp = consent.GrantedAt,
                actor_id = consent.ActorId,
                policy_version = consent.PolicyVersion
            });
            return consent;
        }

        public async Task<ConsentLedger> RevokeConsentAsync(Guid consentId, string actorId, string reason)
        {
            var consent = await _db.Consents.FirstOrDefaultAsync(c => c.ConsentId == consentId);
            if (consent == null) return null;
            consent.Status = "revoked";
            consent.RevokedAt = DateTime.UtcNow;
            consent.ActorId = actorId;
            consent.RevokeReason = reason;
            await _db.SaveChangesAsync();
            // Emit ConsentRevoked event
            var evt = new
            {
                event_type = "ConsentRevoked",
                patient_id = consent.PatientId,
                consent_id = consent.ConsentId,
                entity_type = consent.EntityType,
                data_elements = consent.DataElements,
                purpose_of_use = consent.PurposeOfUse,
                timestamp = consent.RevokedAt,
                actor_id = consent.ActorId,
                policy_version = consent.PolicyVersion
            };
            await _eventPublisher.PublishEventAsync(evt, "ConsentRevoked");
            // Forward to audit-service
            await _auditClient.SendAuditLogAsync(new
            {
                action = "ConsentRevoked",
                patient_id = consent.PatientId,
                consent_id = consent.ConsentId,
                entity_type = consent.EntityType,
                data_elements = consent.DataElements,
                purpose_of_use = consent.PurposeOfUse,
                timestamp = consent.RevokedAt,
                actor_id = consent.ActorId,
                policy_version = consent.PolicyVersion,
                revoke_reason = reason
            });
            return consent;
        }

        public async Task<ConsentLedger> GetConsentByIdAsync(Guid consentId)
        {
            return await _db.Consents.FirstOrDefaultAsync(c => c.ConsentId == consentId);
        }

        public async Task<ConsentLedger[]> QueryConsentsAsync(string patientId, string entityType, string status)
        {
            var query = _db.Consents.AsQueryable();
            if (!string.IsNullOrEmpty(patientId))
                query = query.Where(c => c.PatientId == patientId);
            if (!string.IsNullOrEmpty(entityType))
                query = query.Where(c => c.EntityType == entityType);
            if (!string.IsNullOrEmpty(status))
                query = query.Where(c => c.Status == status);
            return await query.ToArrayAsync();
        }
    }
}
