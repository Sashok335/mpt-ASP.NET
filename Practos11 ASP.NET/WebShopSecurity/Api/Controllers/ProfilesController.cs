using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Security;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController, Authorize]
[Route("api/profiles")]
public sealed class ProfilesController(IUserService users, IAuthorizationService authorization) : ServiceController
{
    [HttpGet("me")]
    public Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken) =>
        GetById(Policies.UserId(User), cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await users.GetByIdAsync(id, cancellationToken);
        if (!result.IsSuccess) return Failure(result.Error!);
        if (!(await authorization.AuthorizeAsync(User, new OwnedResource(result.Value!.Id), Policies.OwnerOrAdmin)).Succeeded)
            return Forbid();
        return Ok(result.Value);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchProfileDto dto, CancellationToken cancellationToken)
    {
        var existing = await users.GetByIdAsync(id, cancellationToken);
        if (!existing.IsSuccess) return Failure(existing.Error!);
        if (!(await authorization.AuthorizeAsync(User, new OwnedResource(existing.Value!.Id), Policies.OwnerOrAdmin)).Succeeded)
            return Forbid();
        var result = await users.PatchProfileAsync(id, dto, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }
}
