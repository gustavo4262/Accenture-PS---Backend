using Exceptions;
using Newtonsoft.Json;
using System.Net;
using Controllers.ResponseType;

namespace CryptoTools.Extensions
{
    public class ResponseWrappingMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseWrappingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                await _next(context);
                return;
            }

            var requestTime = DateTime.UtcNow;
            using var memoryStream = new MemoryStream();
            var currentBody = context.Response.Body;
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);
                context.Response.Body = currentBody;
                memoryStream.Seek(0, SeekOrigin.Begin);

                context.Response.ContentType = "application/json";

                var readToEnd = new StreamReader(memoryStream).ReadToEnd();
                var objResult = JsonConvert.DeserializeObject(readToEnd);
                await context.Response.WriteAsync(new ApiResponse()
                {
                    Success = true,
                    StatusCode = (HttpStatusCode)context.Response.StatusCode,
                    Result = objResult,
                    RequestTime = requestTime,
                    ErrorMessage = null
                }.ToString());
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";

                int? statusCode = ex switch
                {
                    BadRequestException => StatusCodes.Status400BadRequest,
                    NotFoundException => StatusCodes.Status404NotFound,
                    InternalServerErrorException => StatusCodes.Status500InternalServerError,
                    _ => null
                };
                var errorMessage = statusCode is null?
                    "An unexpected error occurred."
                    : ex.Message;

                context.Response.StatusCode = statusCode is null? StatusCodes.Status500InternalServerError : (int)statusCode;
                context.Response.Body = currentBody;
                await context.Response.WriteAsync(new ApiResponse()
                {
                    Success = false,
                    StatusCode = (HttpStatusCode)statusCode,
                    Result = null,
                    RequestTime = requestTime,
                    ErrorMessage = errorMessage
                }.ToString());
            }
        }
    }

    public static class ResponseWrappingMiddlewareExtensions
    {
        public static IApplicationBuilder UseResponseWrappingMiddleware(this IApplicationBuilder builder) =>
            builder.UseMiddleware<ResponseWrappingMiddleware>();
    }
}