namespace WebShopApi.Dtos;

public sealed class OrderDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Status { get; set; }

    public decimal TotalAmount { get; set; }

    public UserSummaryDto? User { get; set; }

    public IReadOnlyList<OrderItemSummaryDto> Items { get; set; } = [];
}
