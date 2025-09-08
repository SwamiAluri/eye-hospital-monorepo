// Event publisher for AuditCreated events (Service Bus)
using System.Threading.Tasks;

namespace Audit.Function
{
    public class AuditEventPublisher
    {
        public Task PublishAuditCreatedAsync(object auditEvent)
        {
            // TODO: Implement Service Bus publish
            return Task.CompletedTask;
        }
    }
}
