namespace WebShopApi.Dtos;

public sealed class UserDto
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public RoleSummaryDto? Role { get; set; }

    public IReadOnlyList<CartSummaryDto> Carts { get; set; } = [];

    public IReadOnlyList<OrderSummaryDto> Orders { get; set; } = [];
}
