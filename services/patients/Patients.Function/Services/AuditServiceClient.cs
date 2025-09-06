using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Patients.Function.Models;

namespace Patients.Function.Services
{
    public class AuditServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _auditServiceUrl;

        public AuditServiceClient(HttpClient httpClient, string auditServiceUrl)
        {
            _httpClient = httpClient;
            _auditServiceUrl = auditServiceUrl;
        }

        public async Task LogChangeAsync(AuditLogRequest log)
        {
            var json = JsonSerializer.Serialize(log);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(_auditServiceUrl, content);
        }
    }
}
