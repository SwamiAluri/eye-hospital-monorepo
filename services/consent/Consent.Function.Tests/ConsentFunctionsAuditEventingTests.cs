using System.Threading.Tasks;
using Xunit;
using Moq;
using Consent.Function.Services;
using Consent.Function.Models;
using System;

namespace Consent.Function.Tests
{
    public class ConsentFunctionsAuditEventingTests
    {
        [Fact]
        public async Task GrantConsent_EmitsEventAndAudit()
        {
            var mockPublisher = new Mock<EventPublisher>("fake-conn", "fake-topic");
            var mockAudit = new Mock<AuditServiceClient>("http://fake-audit");
            var db = new Mock<Data.ConsentDbContext>(null);
            var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<Consent.Function.Services.ConsentService>>();
            var service = new Consent.Function.Services.ConsentService(db.Object, logger.Object, mockPublisher.Object, mockAudit.Object);
            var consent = new ConsentLedger
            {
                PatientId = Guid.NewGuid(),
                EntityType = "record",
                PurposeOfUse = "treatment",
                DataElements = "[\"allergies\"]",
                Status = "granted"
            };
            await service.GrantConsentAsync(consent);
            mockPublisher.Verify(x => x.PublishEventAsync(It.IsAny<object>(), "ConsentGranted"), Times.Once);
            mockAudit.Verify(x => x.SendAuditLogAsync(It.IsAny<object>()), Times.Once);
        }
    }
}
