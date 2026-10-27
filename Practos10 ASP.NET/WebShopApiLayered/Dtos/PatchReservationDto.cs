using System.ComponentModel.DataAnnotations;

namespace WebShopApi.Dtos;

public sealed class PatchReservationDto
{
    [Range(1, int.MaxValue)]
    public int? UserId { get; init; }

    [Range(1, int.MaxValue)]
    public int? ProductId { get; init; }

    [Range(1, int.MaxValue)]
    public int? Quantity { get; init; }
}
