namespace WebShopApi.Dtos;

public sealed class ReservationDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public UserSummaryDto? User { get; set; }

    public ProductSummaryDto? Product { get; set; }
}
