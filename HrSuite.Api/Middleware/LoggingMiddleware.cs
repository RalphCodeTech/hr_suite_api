using Domain;
using Persistence;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text;
using System.Text.Json;

namespace HrSuite.Api.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;
        private readonly IHostEnvironment _env;
        private const int MaxLogBodySize = 1024 * 1024; // 1 MB

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger, IHostEnvironment env)
        {
            _env = env;
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, IServiceProvider serviceProvider)
        {
            var startTime = DateTime.UtcNow;
            var userId = ExtractUserId(httpContext);
            var requestBody = await ReadRequestBody(httpContext.Request);
            var responseBody = string.Empty;

            var originalResponseBodyStream = httpContext.Response.Body;
            using var responseBodyStream = new MemoryStream();
            httpContext.Response.Body = responseBodyStream;

            try
            {
                await _next(httpContext);

                LogRequest(httpContext, requestBody);

                responseBody = await ReadResponseBodyOnce(httpContext.Response);
                LogResponse(httpContext, responseBody);

                // Restore body stream
                responseBodyStream.Position = 0;
                await responseBodyStream.CopyToAsync(originalResponseBodyStream);

                var responseTime = (DateTime.UtcNow - startTime).TotalSeconds.ToString();

                // Log to DB only for errors
                if (httpContext.Response.StatusCode >= 400)
                {
                    AddLoggingToDb(serviceProvider, httpContext, requestBody, responseBody, responseTime, userId);
                }
            }
            catch (Exception ex)
            {
                httpContext.Response.Body = originalResponseBodyStream;
                await HandleExceptionAsync(httpContext, ex, serviceProvider, requestBody, responseBody, (DateTime.UtcNow - startTime).TotalSeconds.ToString(), userId);
            }
        }

        #region Logging Helpers

        private static void LogRequest(HttpContext context, string requestBody)
        {
            Log.Information("Incoming Request: {Method} {Path} {Body}",
                context.Request.Method, context.Request.Path, requestBody);
        }

        private static void LogResponse(HttpContext context, string responseBody)
        {
            if (context.Response.StatusCode >= 500)
                Log.Error("Response: {StatusCode} {Body}", context.Response.StatusCode, responseBody);
            else if (context.Response.StatusCode >= 400)
                Log.Warning("Response: {StatusCode} {Body}", context.Response.StatusCode, responseBody);
            else
                Log.Information("Response: {StatusCode} {Body}", context.Response.StatusCode, responseBody);
        }

        private static string ExtractUserId(HttpContext context)
        {
            var header = context.Request.Headers["Authorization"].ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return string.Empty;

            var token = header[7..].Trim();
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            return jwt?.Claims.FirstOrDefault(c => c.Type == "nameid")?.Value ?? string.Empty;
        }

        #endregion

        #region Body Readers

        private static async Task<string> ReadRequestBody(HttpRequest request)
        {
            if (request.ContentLength > MaxLogBodySize)
                return "[Request body too large to log]";

            request.EnableBuffering();
            request.Body.Position = 0;
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
            return body;
        }

        private static async Task<string> ReadResponseBodyOnce(HttpResponse response)
        {
            if (response.Body.Length > MaxLogBodySize)
                return "[Response body too large to log]";

            response.Body.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(response.Body).ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);
            return responseBody;
        }

        #endregion

        #region Exception Handling

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, IServiceProvider serviceProvider,
            string requestBody, string responseBody, string responseTime, string userId)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            Log.Error(ex, "Unhandled exception");

            var errorResponse = new { StatusCode = 500, Message = "An unexpected error occurred. Please try again later." };

            var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await context.Response.WriteAsync(json);

            var errorLogBody = JsonSerializer.Serialize(new
            {
                Message = ex.Message,
                InnerException = ex.InnerException?.Message
            });

            AddLoggingToDb(serviceProvider, context, requestBody, errorLogBody, responseTime, userId);
        }

        #endregion

        #region DB Logging

        private static string GetClientIpAddress(HttpContext context)
        {
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                var forwardedFor = context.Request.Headers["X-Forwarded-For"].ToString().Split(',').FirstOrDefault();
                if (IPAddress.TryParse(forwardedFor, out var ip))
                    return ip.ToString();
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unavailable";
        }

        private static void AddLoggingToDb(IServiceProvider serviceProvider, HttpContext httpContext,
            string requestBody, string responseBody, string responseTime, string userId)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DataContext>();

                var log = new APILog
                {
                    Request_Timestamp = DateTime.UtcNow,
                    Request_Method = httpContext.Request.Method,
                    Request_URL = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}{httpContext.Request.Path}",
                    Request_Body = requestBody,
                    Caller_IPAddress = GetClientIpAddress(httpContext),
                    User_Id = userId,
                    Created_At = DateTime.UtcNow,
                    Modified_At = DateTime.UtcNow,
                    Response_Status = httpContext.Response.StatusCode.ToString(),
                    Response_Time = responseTime,
                    Response_Body = responseBody,
                    Error_Message = httpContext.Response.StatusCode >= 400 ? responseBody : null
                };

                db.APILogs.Add(log);
                db.SaveChanges();
            }
            catch (Exception dbEx)
            {
                Log.Error(dbEx, "Failed to save APILog to database");
            }
        }

        #endregion
    }
}
