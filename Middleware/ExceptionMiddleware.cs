// ============================================================
// ExceptionMiddleware.cs - Global Error Handler
//
// What is Middleware?
// - Middleware is code that runs on EVERY request before it reaches the controller
// - Think of it as a security guard at the door
// - Our ExceptionMiddleware wraps every request in a try-catch
//
// Why do we need this?
// - Without this, if any service throws an exception, the app crashes with a 500 error
// - With this, we catch specific exceptions and return clean JSON error responses
//
// Exception to HTTP Status Code mapping:
// - KeyNotFoundException      -> 404 Not Found       (e.g. product not found)
// - UnauthorizedAccessException -> 401 Unauthorized  (e.g. wrong password, not your product)
// - ArgumentException         -> 400 Bad Request     (e.g. email already registered)
// - Any other Exception       -> 500 Internal Server Error
// ============================================================

using System.Net;
using System.Text.Json;

namespace ekart.Middleware
{
    public class ExceptionMiddleware
    {
        // _next represents the next piece of middleware or the controller in the pipeline
        private readonly RequestDelegate _next;

        // _logger lets us write error messages to the console/log files
        private readonly ILogger<ExceptionMiddleware> _logger;

        // Constructor - ASP.NET injects these automatically
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // -------------------------------------------------------
        // InvokeAsync - This method runs for EVERY incoming HTTP request
        // -------------------------------------------------------
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Try to pass the request to the next middleware or controller
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                // Something was not found (e.g. product ID does not exist)
                _logger.LogWarning("Not Found: " + ex.Message);
                await WriteErrorResponse(context, HttpStatusCode.NotFound, ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                // Access denied (e.g. wrong password, trying to edit someone else's product)
                _logger.LogWarning("Unauthorized: " + ex.Message);
                await WriteErrorResponse(context, HttpStatusCode.Unauthorized, ex.Message);
            }
            catch (ArgumentException ex)
            {
                // Bad input (e.g. email already registered)
                _logger.LogWarning("Bad Request: " + ex.Message);
                await WriteErrorResponse(context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                // Something unexpected happened - log the full error for debugging
                _logger.LogError(ex, "An unexpected error occurred");
                await WriteErrorResponse(context, HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.");
            }
        }

        // -------------------------------------------------------
        // WriteErrorResponse - Writes a clean JSON error response
        // Example response: { "error": "Product not found" }
        // -------------------------------------------------------
        private static async Task WriteErrorResponse(HttpContext context, HttpStatusCode statusCode, string errorMessage)
        {
            // Set the response content type to JSON
            context.Response.ContentType = "application/json";

            // Set the HTTP status code (e.g. 404, 401, 400, 500)
            context.Response.StatusCode = (int)statusCode;

            // Create the error response object and serialize it to JSON
            var errorResponse = new { error = errorMessage };
            string jsonResponse = JsonSerializer.Serialize(errorResponse);

            // Write the JSON response to the HTTP response body
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
