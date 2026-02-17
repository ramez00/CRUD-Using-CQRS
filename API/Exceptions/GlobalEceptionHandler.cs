using Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace API.Exceptions;

public sealed class GlobalExceptionHandler(IProblemDetailsService detailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problem = exception switch
        {
            ValidationException validationException =>  new ValidationProblemDetails(
                validationException.Errors.GroupBy(e => e.PropertyName)
                                            .ToDictionary(s => s.Key,s => s.Select(e => e.ErrorMessage)
                                            .ToArray()))
            {
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest
            },
            NotFoundException notFoundException => new ProblemDetails
            {
                Title = "Not Found",
                Detail = notFoundException.Message,
                Status = StatusCodes.Status404NotFound
            },
            _ => new ProblemDetails{
                Title = "An unexpected error occurred!",
                Detail = "An unexpected error occurred! Please try again later.",
                Status = StatusCodes.Status500InternalServerError
                }  

        };
        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

        await detailsService.WriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem
            }
        );
        return true;
    }
}