using System.Net;
using System.Text.Json;

namespace WMS.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unhandled exception on {Method} {Path} at {Time}",
                    context.Request.Method,
                    context.Request.Path,
                    DateTime.Now);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var response = new ErrorResponse
            {
                Timestamp = DateTime.Now
            };

            switch (ex)
            {
                // -- 404 Not Found -------------------------
                case KeyNotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.Message    = "Resource not found";
                    response.Detail     = ex.Message;
                    break;

                // -- 400 Bad Request -----------------------
                case ArgumentException:
                case InvalidOperationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message    = "Bad request";
                    response.Detail     = ex.Message;
                    break;

                // -- 401 Unauthorized ----------------------
                case UnauthorizedAccessException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.Message    = "Unauthorized access";
                    response.Detail     = ex.Message;
                    break;

                // -- Business Logic Exceptions -------------
                case Exception when ex.Message.Contains("not found"):
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.Message    = "Resource not found";
                    response.Detail     = ex.Message;
                    break;

                case Exception when ex.Message.Contains("already exists"):
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    response.Message    = "Conflict - resource already exists";
                    response.Detail     = ex.Message;
                    break;

                case Exception when ex.Message.Contains("Invalid username or password"):
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.Message    = "Authentication failed";
                    response.Detail     = ex.Message;
                    break;

                case Exception when ex.Message.Contains("Already checked in"):
                case Exception when ex.Message.Contains("already checked"):
                case Exception when ex.Message.Contains("not checked in"):
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message    = "Attendance error";
                    response.Detail     = ex.Message;
                    break;

                case Exception when ex.InnerException?.Message.Contains("FOREIGN KEY") == true
                                 || ex.InnerException?.Message.Contains("REFERENCE")   == true:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message    = "Cannot delete - record is referenced by other data";
                    response.Detail     = "Remove or reassign related records first";
                    break;

                case Exception when ex.InnerException?.Message.Contains("UNIQUE") == true
                                 || ex.InnerException?.Message.Contains("duplicate") == true:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    response.Message    = "Duplicate entry - record already exists";
                    response.Detail     = ex.Message;
                    break;

                // -- 500 Internal Server Error (default) ---
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response.Message    = "An unexpected error occurred";
                    response.Detail     = ex.Message;
                    break;
            }

            context.Response.StatusCode = response.StatusCode;

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
