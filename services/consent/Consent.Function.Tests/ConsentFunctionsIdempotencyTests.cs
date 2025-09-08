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
    public class ConsentFunctionsIdempotencyTests
    {
        [Fact]
        public async Task GrantConsent_ReturnsSameConsent_OnDuplicateRequest()
        {
            var context1 = new DefaultHttpContext();
            var patientId = Guid.NewGuid();
            var entityType = "record";
            var dataElements = "[\"allergies\"]";
            var payload = new ConsentLedger
            {
                PatientId = patientId,
                EntityType = entityType,
                PurposeOfUse = "treatment",
                DataElements = dataElements
            };
            context1.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)));
            context1.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var result1 = await ConsentFunctions.GrantConsent(context1.Request, logger);
            var ok1 = Assert.IsType<OkObjectResult>(result1);
            var consent1 = ok1.Value as ConsentLedger;

            // Second identical request
            var context2 = new DefaultHttpContext();
            context2.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)));
            context2.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var result2 = await ConsentFunctions.GrantConsent(context2.Request, logger);
            var ok2 = Assert.IsType<OkObjectResult>(result2);
            var consent2 = ok2.Value as ConsentLedger;

            Assert.Equal(consent1.ConsentId, consent2.ConsentId);
        }
    }
}
