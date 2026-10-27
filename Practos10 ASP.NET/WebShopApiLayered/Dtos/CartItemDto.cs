namespace WebShopApi.Dtos;

public sealed class CartItemDto
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public CartSummaryDto? Cart { get; set; }

    public ProductSummaryDto? Product { get; set; }
}
