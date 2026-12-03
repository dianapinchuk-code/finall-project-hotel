using Application.Categories.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class CategoryErrorExtensions
{
    public static ObjectResult ToObjectResult(this CategoryException exception)
    {
        var statusCode = exception switch
        {
            CategoryAlreadyExistsException => StatusCodes.Status409Conflict,
            CategoryNotFoundException => StatusCodes.Status404NotFound,
            CategoryUnhandledException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Category exception handler is not implemented.")
        };

        return new ObjectResult(new ProblemDetails
        {
            Status = statusCode,
            Title = exception.Message
        })
        {
            StatusCode = statusCode
        };
    }
}