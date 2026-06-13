using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PharmacyManagementSystem.DTOs;

namespace PharmacyManagementSystem.Middleware
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
        {
            _next = next; // The next middleware in the pipeline
            _logger = logger;
        }

        // InvokeAsync is triggered on every single HTTP Request.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Attempt to execute the rest of the application (Controllers, Services)
                await _next(context); 
            }
            catch (Exception ex)
            {
                // If any code throws an error, it bubbles up to here. We log it and handle it cleanly.
                _logger.LogError(ex, "An unhandled exception has occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "An internal server error occurred.";

            switch (exception)
            {
                case ArgumentException _:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    message = exception.Message;
                    break;
                case KeyNotFoundException _:
                    statusCode = (int)HttpStatusCode.NotFound;
                    message = exception.Message;
                    break;
                case UnauthorizedAccessException _:
                    statusCode = (int)HttpStatusCode.Unauthorized;
                    message = exception.Message;
                    break;
                case InvalidOperationException _:
                    statusCode = (int)HttpStatusCode.Conflict;
                    message = exception.Message;
                    break;
                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    message = exception.Message; // Ideally hide this in prod
                    break;
            }

            context.Response.StatusCode = statusCode;

            var response = new ErrorResponseDto
            {
                Message = message,
                StatusCode = statusCode,
                Timestamp = DateTime.UtcNow
            };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}
