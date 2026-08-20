using System.Net;
using System.Text.Json;

namespace WorkflowService.Middleware
{
    /// <summary>
    /// Global exception handler for WorkflowService.
    /// Catches any unhandled exception and converts it to a consistent JSON error response.
    /// Keeps controllers and services clean — no try/catch needed in business logic.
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
        /// Mapping:
        ///   ArgumentException          → 400 Bad Request  (invalid state, missing data, bad transition)
        ///   InvalidOperationException  → 409 Conflict     (duplicate workflow record)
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
