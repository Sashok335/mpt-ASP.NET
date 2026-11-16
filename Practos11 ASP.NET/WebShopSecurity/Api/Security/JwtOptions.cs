using System.ComponentModel.DataAnnotations;

namespace WebShopApi.Security;

public sealed class JwtOptions
{
    [Required] public string Issuer { get; init; } = "";
    [Required] public string Audience { get; init; } = "";
    [Required, MinLength(64)] public string SigningKey { get; init; } = "";
    [Range(1, 120)] public int LifetimeMinutes { get; init; } = 30;
}
