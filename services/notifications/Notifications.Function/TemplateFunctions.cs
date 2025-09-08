using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Notifications.Domain.Interfaces;
using Notifications.Domain.Models;

namespace Notifications.Function
{
    public class TemplateFunctions
    {
        private readonly INotificationTemplateService _templateService;
        public TemplateFunctions(INotificationTemplateService templateService)
        {
            _templateService = templateService;
        }

        [FunctionName("GetTemplates")]
        public async Task<IActionResult> GetTemplates(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "templates")] HttpRequest req,
            ILogger log)
        {
            var templates = await _templateService.GetTemplatesAsync();
            return new OkObjectResult(templates);
        }

        [FunctionName("GetTemplateById")]
        public async Task<IActionResult> GetTemplateById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "templates/{id}")] HttpRequest req,
            Guid id,
            ILogger log)
        {
            var template = await _templateService.GetTemplateByIdAsync(id);
            if (template == null) return new NotFoundResult();
            return new OkObjectResult(template);
        }

        [FunctionName("CreateTemplate")]
        public async Task<IActionResult> CreateTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "templates")] HttpRequest req,
            ILogger log)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var template = System.Text.Json.JsonSerializer.Deserialize<NotificationTemplate>(body);
            if (template == null) return new BadRequestObjectResult("Invalid template");
            var created = await _templateService.CreateTemplateAsync(template);
            return new OkObjectResult(created);
        }

        [FunctionName("UpdateTemplate")]
        public async Task<IActionResult> UpdateTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "templates/{id}")] HttpRequest req,
            Guid id,
            ILogger log)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var template = System.Text.Json.JsonSerializer.Deserialize<NotificationTemplate>(body);
            if (template == null) return new BadRequestObjectResult("Invalid template");
            template.Id = id;
            var updated = await _templateService.UpdateTemplateAsync(template);
            if (updated == null) return new NotFoundResult();
            return new OkObjectResult(updated);
        }

        [FunctionName("DeleteTemplate")]
        public async Task<IActionResult> DeleteTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "templates/{id}")] HttpRequest req,
            Guid id,
            ILogger log)
        {
            await _templateService.DeleteTemplateAsync(id);
            return new OkResult();
        }
    }
}
