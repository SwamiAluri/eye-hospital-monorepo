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
    public class ConsentFunctionsErrorTests
    {
        [Fact]
        public async Task RevokeConsent_ReturnsNotFound_IfConsentDoesNotExist()
        {
            var context = new DefaultHttpContext();
            context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{\"revoke_reason\":\"test\"}"));
            context.Request.Headers["Authorization"] = "Bearer demo-jwt-token";
            var logger = NullLoggerFactory.Instance.CreateLogger("test");
            var result = await ConsentFunctions.RevokeConsent(context.Request, Guid.NewGuid().ToString(), logger);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
