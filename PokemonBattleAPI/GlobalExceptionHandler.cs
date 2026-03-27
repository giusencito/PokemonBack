using Common.Core.Exception;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PokemonBattleAPI
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problemDetails = new ProblemDetails();

            problemDetails.Instance = httpContext.Request.Path;

            var statusCode = GetStatusCode(exception) ?? httpContext.Response.StatusCode;
            problemDetails.Status = statusCode;
            httpContext.Response.StatusCode = statusCode;
            problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1";


            if (exception is FluentValidation.ValidationException fluentException)
            {
                problemDetails.Title = "El modelo de datos no es correcto o no cumple con las reglas de negocio.";
                problemDetails.Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1";
                List<string> validationErrors = new List<string>();
                foreach (var error in fluentException.Errors)
                {
                    validationErrors.Add(error.ErrorMessage);
                }
                problemDetails.Extensions.Add("errors", validationErrors);
            }
            else
            {
                problemDetails.Title = exception.Message;
            }
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken).ConfigureAwait(false);
            return true;
        }
        private static int? GetStatusCode(Exception exception) =>
          exception switch
          {
              UnauthorizedAccessException => StatusCodes.Status403Forbidden,
              BadRequestException => StatusCodes.Status400BadRequest,
              NotFoundException => StatusCodes.Status404NotFound,
              FluentValidation.ValidationException => StatusCodes.Status400BadRequest,
              _ => null
          };
    }
}
