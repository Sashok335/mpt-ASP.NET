using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Security;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController, Authorize]
[Route("api/reservations")]
public sealed class ReservationsController(IReservationService service, IAuthorizationService authorization) : ServiceController
{
    private async Task<bool> CanAccess(int userId) =>
        (await authorization.AuthorizeAsync(User, new OwnedResource(userId), Policies.OwnerOrAdmin)).Succeeded;

    [HttpGet, Authorize(Policy = Policies.AdminOnly)]
    public async Task<ActionResult<IReadOnlyList<ReservationDto>>> GetAll(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await service.GetAllAsync(page, pageSize, cancellationToken);
        if (!result.IsSuccess) return Failure(result.Error!);
        Response.Headers["X-Total-Count"] = result.Value!.TotalCount.ToString(CultureInfo.InvariantCulture);
        return Ok(result.Value.Items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservationDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        if (!result.IsSuccess) return Failure(result.Error!);
        return await CanAccess(result.Value!.UserId) ? Ok(result.Value) : Forbid();
    }

    [HttpPost]
    [HttpPost("reserve")]
    [ProducesResponseType<ReservationDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ReservationDto>> Reserve(CreateReservationDto dto, CancellationToken cancellationToken)
    {
        if (!await CanAccess(dto.UserId)) return Forbid();
        var result = await service.ReserveAsync(dto, cancellationToken);
        return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value) : Failure(result.Error!);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateReservationDto dto, CancellationToken cancellationToken)
    {
        var existing = await service.GetByIdAsync(id, cancellationToken);
        if (!existing.IsSuccess) return Failure(existing.Error!);
        if (!await CanAccess(existing.Value!.UserId) || !await CanAccess(dto.UserId)) return Forbid();
        var result = await service.UpdateAsync(id, dto, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchReservationDto dto, CancellationToken cancellationToken)
    {
        var existing = await service.GetByIdAsync(id, cancellationToken);
        if (!existing.IsSuccess) return Failure(existing.Error!);
        if (!await CanAccess(existing.Value!.UserId) || (dto.UserId.HasValue && !await CanAccess(dto.UserId.Value))) return Forbid();
        var result = await service.PatchAsync(id, dto, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var existing = await service.GetByIdAsync(id, cancellationToken);
        if (!existing.IsSuccess) return Failure(existing.Error!);
        if (!await CanAccess(existing.Value!.UserId)) return Forbid();
        var result = await service.CancelAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var existing = await service.GetByIdAsync(id, cancellationToken);
        if (!existing.IsSuccess) return Failure(existing.Error!);
        if (!await CanAccess(existing.Value!.UserId)) return Forbid();
        var result = await service.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }
}
