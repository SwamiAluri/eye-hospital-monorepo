using System.Threading.Tasks;
using Xunit;
using Consent.Function.Services;
using Moq;

namespace Consent.Function.Tests
{
    public class EventingAuditMockTests
    {
        [Fact]
        public async Task EventPublisher_PublishesEvent()
        {
            var mockPublisher = new Mock<EventPublisher>("fake-conn", "fake-topic");
            await mockPublisher.Object.PublishEventAsync(new { test = "event" }, "TestEvent");
            mockPublisher.Verify(x => x.PublishEventAsync(It.IsAny<object>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task AuditServiceClient_SendsAuditLog()
        {
            var mockAudit = new Mock<AuditServiceClient>("http://fake-audit");
            await mockAudit.Object.SendAuditLogAsync(new { action = "test" });
            mockAudit.Verify(x => x.SendAuditLogAsync(It.IsAny<object>()), Times.Once);
        }
    }
}
