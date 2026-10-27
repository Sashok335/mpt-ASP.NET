namespace WebShopApi.Dtos;

public sealed class ProductDto
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public int StockQuantity { get; set; }

    public CategorySummaryDto? Category { get; set; }
}
