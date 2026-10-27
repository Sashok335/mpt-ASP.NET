using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/reservations")]
public sealed class ReservationsController(IReservationService service)
    : CrudController<ReservationDto, CreateReservationDto, UpdateReservationDto, PatchReservationDto>(service)
{
    protected override int GetCreatedId(ReservationDto dto) => dto.Id;

    [HttpPost("reserve")]
    [ProducesResponseType<ReservationDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationDto>> Reserve(CreateReservationDto dto, CancellationToken cancellationToken)
    {
        var result = await service.ReserveAsync(dto, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : Failure(result.Error!);
    }

    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await service.CancelAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }
}
