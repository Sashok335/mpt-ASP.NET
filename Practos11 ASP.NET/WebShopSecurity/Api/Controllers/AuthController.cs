using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ServiceController
{
    [AllowAnonymous, HttpPost("register")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto, CancellationToken cancellationToken)
    {
        var result = await auth.RegisterAsync(dto, cancellationToken);
        return result.IsSuccess ? Created($"/api/profiles/{result.Value!.User.Id}", result.Value) : Failure(result.Error!);
    }

    [AllowAnonymous, HttpPost("login"), EnableRateLimiting("login")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto, CancellationToken cancellationToken)
    {
        var result = await auth.LoginAsync(dto, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Failure(result.Error!);
    }
}
