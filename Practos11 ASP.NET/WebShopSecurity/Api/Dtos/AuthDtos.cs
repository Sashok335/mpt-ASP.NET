using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebShopApi.Dtos;

public interface IPasswordInput
{
    string? Password { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class RegisterDto : IPasswordInput
{
    [Required, StringLength(100), RegularExpression(@"[A-Za-z0-9._-]{3,100}")]
    public required string Login { get; init; }
    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}

public sealed class LoginDto
{
    [Required, StringLength(100)]
    public required string Login { get; init; }
    [Required, StringLength(128)]
    public required string Password { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class PatchProfileDto : IPasswordInput
{
    [StringLength(100, MinimumLength = 3), RegularExpression(@"[A-Za-z0-9._-]{3,100}")]
    public string? Login { get; init; }
    [StringLength(128, MinimumLength = 8)]
    public string? Password { get; init; }
}

public sealed record AuthResponseDto(string AccessToken, DateTime ExpiresAt, UserDto User);
