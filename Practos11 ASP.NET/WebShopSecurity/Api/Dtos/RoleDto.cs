namespace WebShopApi.Dtos;

public sealed class RoleDto
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public IReadOnlyList<UserSummaryDto> Users { get; set; } = [];
}
