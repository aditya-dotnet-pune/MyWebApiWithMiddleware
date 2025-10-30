using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Serilog;
using MyWebApiWithMiddleware.Exceptions;

namespace MyWebApiWithMiddleware.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Continue the pipeline
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log error with Serilog (structured)
                Log.Error(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

                // Return standardized JSON error
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = exception switch
            {
                AppException appEx => (appEx.StatusCode, appEx.Message),
                ArgumentNullException argEx => ((int)HttpStatusCode.BadRequest, argEx.Message),
                KeyNotFoundException keyEx => ((int)HttpStatusCode.NotFound, keyEx.Message),
                _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.")
            };

            context.Response.StatusCode = statusCode;

            var payload = new
            {
                statusCode,
                message,
                // in production consider omitting exception details
                detail = exception is AppException ? null : exception.Message
            };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            return context.Response.WriteAsync(json);
        }
    }
}
