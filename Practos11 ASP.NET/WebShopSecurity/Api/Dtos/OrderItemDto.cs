namespace WebShopApi.Dtos;

public sealed class OrderItemDto
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public OrderSummaryDto? Order { get; set; }

    public ProductSummaryDto? Product { get; set; }
}
