using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API
{
    /// <summary>
    /// Turns exceptions into problem responses. Unexpected errors are logged, and the caller
    /// gets a general message that gives away no internal details.
    /// </summary>
    public class ApiExceptionHandler(IProblemDetailsService problemDetails, ILogger<ApiExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, detail) = exception switch
            {
                ValidationException e => (StatusCodes.Status400BadRequest, GetMessage(e)),
                ArgumentException e => (StatusCodes.Status400BadRequest, e.Message),
                KeyNotFoundException e => (StatusCodes.Status404NotFound, e.Message),
                DbUpdateConcurrencyException => (StatusCodes.Status409Conflict,
                    "Someone else changed or deleted this record. Please refresh and try again."),
                DbUpdateException => (StatusCodes.Status409Conflict,
                    "The change could not be saved. A value may be too long or already in use, or other records may depend on this one."),
                _ => (StatusCodes.Status500InternalServerError, "Something went wrong. Please try again.")
            };

            if (status == StatusCodes.Status500InternalServerError || exception is DbUpdateException)
                logger.LogError(exception, "{Method} {Path} failed", httpContext.Request.Method, httpContext.Request.Path);

            httpContext.Response.StatusCode = status;
            return await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails { Status = status, Detail = detail }
            });
        }

        private static string GetMessage(ValidationException exception) =>
            exception.Errors.Any()
                ? string.Join(" ", exception.Errors.Select(e => e.ErrorMessage).Distinct())
                : exception.Message;
    }
}

