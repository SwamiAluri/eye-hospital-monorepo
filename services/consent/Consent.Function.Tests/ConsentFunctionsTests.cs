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
    public class ConsentFunctionsTests
    {
        [Fact]
        public async Task GrantConsent_ReturnsOk_ForValidRequest()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(new ConsentLedger
            {
                PatientId = Guid.NewGuid(),
                EntityType = "record",
                PurposeOfUse = "treatment",
                DataElements = "[\"allergies\",\"medications\"]"
            })));
            context.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var logger = NullLoggerFactory.Instance.CreateLogger("test");

            // Act
            var result = await ConsentFunctions.GrantConsent(context.Request, logger);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        // Add more tests for revoke, check, query, get by id, validation, security, error cases
    }
}
