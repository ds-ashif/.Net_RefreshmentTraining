using System.Net;
using System.Text.Json;

namespace MonolithAPI.Middleware
{
    /// <summary>
    /// Global exception handler that sits in the middleware pipeline.
    /// Catches any unhandled exception thrown by controllers or services
    /// and converts it into a consistent JSON error response.
    /// This means we don't need try/catch blocks in every controller.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        #region Fields

        private readonly RequestDelegate _next;

        #endregion

        #region Constructor

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        #endregion

        #region Middleware Invocation

        /// <summary>Passes the request down the pipeline and catches any exception on the way back.</summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        #endregion

        #region Private Helpers

        /// <summary>
        /// Maps exception types to HTTP status codes and writes a JSON error body.
        ///
        /// Mapping:
        ///   ArgumentException          → 400 Bad Request  (invalid input, e.g. category not found)
        ///   InvalidOperationException  → 409 Conflict     (business rule violation, e.g. duplicate SKU)
        ///   Anything else              → 500 Internal Server Error
        /// </summary>
        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = exception switch
            {
                ArgumentException         => (int)HttpStatusCode.BadRequest,
                InvalidOperationException => (int)HttpStatusCode.Conflict,
                _                         => (int)HttpStatusCode.InternalServerError
            };

            var response = new
            {
                success = false,
                message = exception.Message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        #endregion
    }
}
