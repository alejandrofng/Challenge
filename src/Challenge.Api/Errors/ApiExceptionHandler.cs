using Challenge.Application.Exceptions;
using Challenge.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Challenge.Api.Errors
{
    internal sealed class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int? status = exception switch
            {
                ForbiddenException => StatusCodes.Status403Forbidden,
                NotFoundException => StatusCodes.Status404NotFound,
                _ => null,
            };
            if (status is null)
            {
                return false;
            }
            var code = exception switch
            {
                AppException appException => appException.Code,
                DomainException domainException => domainException.Code,
                _ => "error",
            };
            httpContext.Response.StatusCode = status.Value;
            return await problemDetailsService.TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    Exception = exception,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = status,
                        Title = code,
                        Detail = exception.Message,
                        Extensions = { ["code"] = code },
                    },
                }
            );
        }
    }
}
