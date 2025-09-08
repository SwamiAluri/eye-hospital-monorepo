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
    public class ConsentFunctionsValidationTests
    {
        [Fact]
        public async Task GrantConsent_ReturnsBadRequest_IfMissingRequiredFields()
        {
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
            context.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var result = await ConsentFunctions.GrantConsent(context.Request, logger);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GrantConsent_ReturnsBadRequest_IfInvalidEntityType()
        {
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new ConsentLedger
            {
                PatientId = Guid.NewGuid(),
                EntityType = "invalidtype",
                PurposeOfUse = "treatment",
                DataElements = "[\"allergies\"]"
            })));
            context.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var result = await ConsentFunctions.GrantConsent(context.Request, logger);
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
