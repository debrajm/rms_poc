using EsaySoft.Rms.API.Utilities.RequestResponse;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Net;

namespace EsaySoft.Rms.API.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Serilog.ILogger _logger;
        public GlobalExceptionHandlerMiddleware(RequestDelegate next)
        {
            _logger = Log.ForContext<GlobalExceptionHandlerMiddleware>(); 
            _next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            //var errors = new List<string> { ex.Message };
            //var message = $"Error Code:{context.Response.StatusCode}, Please check the RMS API logs for the details";
            //var response = ApiResponse<object>.ErrorResponse(errors, message, context.Response.StatusCode);
            // Log error to Serilog
            _logger.Error($"Exceptions: {exception}", "Unhandled exception caught in global middleware");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var errorDetails = new
            {
                StatusCode = context.Response.StatusCode,
                Message = $"Error Code:{context.Response.StatusCode}, Please check the RMS API logs for the details"
            };
            var serializeText = JsonConvert.SerializeObject(errorDetails);
            await context.Response.WriteAsync(serializeText);
        }

    }
}
