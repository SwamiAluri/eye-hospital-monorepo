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
    public class ConsentFunctionsCheckQueryTests
    {
        [Fact]
        public async Task CheckConsent_ReturnsAllowed_WhenConsentExists()
        {
            // Grant consent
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
            await ConsentFunctions.GrantConsent(contextGrant.Request, logger);

            // Check consent
            var contextCheck = new DefaultHttpContext();
            var checkPayload = new { patient_id = patientId, entity_type = "record", data_element = "allergies", purpose_of_use = "treatment" };
            contextCheck.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(checkPayload)));
            contextCheck.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var checkResult = await ConsentFunctions.CheckConsent(contextCheck.Request, logger);
            var ok = Assert.IsType<OkObjectResult>(checkResult);
            Assert.Contains("allowed", ok.Value.ToString());
        }

        [Fact]
        public async Task QueryConsents_ReturnsConsents_ForPatient()
        {
            // Grant consent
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
            await ConsentFunctions.GrantConsent(contextGrant.Request, logger);

            // Query consents
            var contextQuery = new DefaultHttpContext();
            contextQuery.Request.QueryString = new QueryString($"?patient_id={patientId}");
            contextQuery.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var queryResult = await ConsentFunctions.QueryConsents(contextQuery.Request, logger);
            var ok = Assert.IsType<OkObjectResult>(queryResult);
            Assert.NotNull(ok.Value);
        }
    }
}
