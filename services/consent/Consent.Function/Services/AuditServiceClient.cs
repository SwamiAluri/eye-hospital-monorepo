using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Consent.Function.Services
{
    public class AuditServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _auditServiceUrl;

        public AuditServiceClient(string auditServiceUrl)
        {
            _httpClient = new HttpClient();
            _auditServiceUrl = auditServiceUrl;
        }

        public async Task SendAuditLogAsync(object auditPayload)
        {
            var json = JsonConvert.SerializeObject(auditPayload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(_auditServiceUrl, content);
        }
    }
}
