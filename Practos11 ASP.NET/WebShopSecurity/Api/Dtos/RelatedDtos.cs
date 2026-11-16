namespace WebShopApi.Dtos;

public sealed class RoleSummaryDto
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;
}

public sealed class UserSummaryDto
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;
}

public sealed class CategorySummaryDto
{
    public int Id { get; set; }

    public string CategoryName { get; set; } = null!;
}

public sealed class ProductSummaryDto
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }
}

public sealed class CartSummaryDto
{
    public int Id { get; set; }

    public int UserId { get; set; }
}

public sealed class CartItemSummaryDto
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    public ProductSummaryDto? Product { get; set; }
}

public sealed class OrderSummaryDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Status { get; set; }

    public decimal TotalAmount { get; set; }
}

public sealed class OrderItemSummaryDto
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public ProductSummaryDto? Product { get; set; }
}
