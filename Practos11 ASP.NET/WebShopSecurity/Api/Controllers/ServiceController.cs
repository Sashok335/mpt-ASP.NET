using Microsoft.AspNetCore.Mvc;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

public abstract class ServiceController : ControllerBase
{
    protected ObjectResult Failure(ServiceError error) => Problem(
        detail: error.Message,
        statusCode: error.Kind switch
        {
            ServiceErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
            ServiceErrorKind.NotFound => StatusCodes.Status404NotFound,
            ServiceErrorKind.Validation => StatusCodes.Status400BadRequest,
            ServiceErrorKind.Conflict => StatusCodes.Status409Conflict,
            _ => throw new ArgumentOutOfRangeException(nameof(error))
        });
}
