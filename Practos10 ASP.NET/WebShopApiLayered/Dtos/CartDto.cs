namespace WebShopApi.Dtos;

public sealed class CartDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public UserSummaryDto? User { get; set; }

    public IReadOnlyList<CartItemSummaryDto> Items { get; set; } = [];
}
