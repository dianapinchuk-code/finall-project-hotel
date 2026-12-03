using Application.Rooms.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RoomErrorExtensions
{
    public static ObjectResult ToObjectResult(this RoomException exception)
    {
        var statusCode = exception switch
        {
            RoomAlreadyExistsException => StatusCodes.Status409Conflict,
            RoomNotFoundException or RoomCategoriesNotFoundException => StatusCodes.Status404NotFound,
            RoomUnhandledException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Room exception handler is not implemented.")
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