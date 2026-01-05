using System.Net;
using System.Text.Json;
using StudentManager.API.Models;

namespace StudentManager.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env; // To check if we are in Dev or Prod

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // 1. Determine Status Code based on Exception Type
            context.Response.StatusCode = exception switch
            {
                // 400 Bad Request
                ArgumentNullException => (int)HttpStatusCode.BadRequest,
                ArgumentException => (int)HttpStatusCode.BadRequest,
                InvalidOperationException => (int)HttpStatusCode.BadRequest,

                // 401 Unauthorized
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,

                // 404 Not Found
                KeyNotFoundException => (int)HttpStatusCode.NotFound,

                // 409 Conflict (e.g., Duplicate Key in DB)
                // Note: DbUpdateException often wraps the real SQL error, handled generally here
                Microsoft.EntityFrameworkCore.DbUpdateException => (int)HttpStatusCode.Conflict,

                // 501 Not Implemented
                NotImplementedException => (int)HttpStatusCode.NotImplemented,

                // Default: 500 Internal Server Error
                _ => (int)HttpStatusCode.InternalServerError
            };

            // 2. Customize the Error Message
            // For 500 errors in Production, hide the details. 
            // For 4xx errors (validation, not found), show the message.
            string message;

            if (context.Response.StatusCode == (int)HttpStatusCode.InternalServerError)
            {
                message = _env.IsDevelopment()
                    ? exception.Message // Show error in Dev
                    : "Internal Server Error. Please contact support."; // Hide in Prod
            }
            else
            {
                // For 400, 404, etc., the exception message is usually intended for the user
                // e.g., "Student with ID 5 not found"
                message = exception.Message;
            }

            var response = new ErrorResponse
            {
                StatusCode = context.Response.StatusCode,
                Message = message
            };

            await context.Response.WriteAsync(response.ToString());
        }
    }
}