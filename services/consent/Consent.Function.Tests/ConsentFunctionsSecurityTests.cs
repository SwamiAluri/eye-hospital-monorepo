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
    public class ConsentFunctionsSecurityTests
    {
        [Fact]
        public async Task GrantConsent_ReturnsUnauthorized_IfNoJwt()
        {
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new ConsentLedger
            {
                PatientId = Guid.NewGuid(),
                EntityType = "record",
                PurposeOfUse = "treatment",
                DataElements = "[\"allergies\"]"
            })));
            // No Authorization header
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var result = await ConsentFunctions.GrantConsent(context.Request, logger);
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task GrantConsent_ReturnsForbid_IfRoleNotAllowed()
        {
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new ConsentLedger
            {
                PatientId = Guid.NewGuid(),
                EntityType = "record",
                PurposeOfUse = "treatment",
                DataElements = "[\"allergies\"]"
            })));
            context.Request.Headers["Authorization"] = "Bearer fake-jwt-nonpatient"; // Simulate non-patient/admin
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var result = await ConsentFunctions.GrantConsent(context.Request, logger);
            Assert.IsType<ForbidResult>(result);
        }
    }
}
