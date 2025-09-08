using System;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Consent.Function.Functions;
using Consent.Function.Models;
using Newtonsoft.Json;
using System.IO;
using System.Text;

namespace Consent.Function.Tests
{
    public class ConsentFunctionsRevokeTests
    {
        [Fact]
        public async Task RevokeConsent_ReturnsOk_ForValidRequest()
        {
            // First, grant a consent
            var contextGrant = new DefaultHttpContext();
            var patientId = Guid.NewGuid();
            var payload = new ConsentLedger
            {
                PatientId = patientId,
                EntityType = "record",
                PurposeOfUse = "treatment",
                DataElements = "[\"allergies\"]"
            };
            contextGrant.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)));
            contextGrant.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var grantResult = await ConsentFunctions.GrantConsent(contextGrant.Request, logger);
            var ok = Assert.IsType<OkObjectResult>(grantResult);
            var granted = ok.Value as ConsentLedger;

            // Now, revoke it
            var contextRevoke = new DefaultHttpContext();
            contextRevoke.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{\"revoke_reason\":\"test\"}"));
            contextRevoke.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var revokeResult = await ConsentFunctions.RevokeConsent(contextRevoke.Request, granted.ConsentId.ToString(), logger);
            Assert.IsType<OkObjectResult>(revokeResult);
        }
    }
}
