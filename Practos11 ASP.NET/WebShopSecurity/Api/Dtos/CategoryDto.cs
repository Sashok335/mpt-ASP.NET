namespace WebShopApi.Dtos;

public sealed class CategoryDto
{
    public int Id { get; set; }

    public string CategoryName { get; set; } = null!;

    public IReadOnlyList<ProductSummaryDto> Products { get; set; } = [];
}
