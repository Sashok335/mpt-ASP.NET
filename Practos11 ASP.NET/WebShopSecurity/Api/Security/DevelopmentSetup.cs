using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Security;

public static class DevelopmentSetup
{
    public static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WebShopSecurity");
    public static void ConfigureKey(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment() || !string.IsNullOrEmpty(builder.Configuration["Jwt:SigningKey"])) return;
        Directory.CreateDirectory(Folder);
        var path = Path.Combine(Folder, "jwt-signing-key.txt");
        if (!File.Exists(path)) File.WriteAllText(path, Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)));
        builder.Configuration["Jwt:SigningKey"] = File.ReadAllText(path).Trim();
    }

    public static async Task SeedAsync(IServiceProvider provider, CancellationToken cancellationToken = default)
    {
        using var scope = provider.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var roles = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>();
        Directory.CreateDirectory(Folder);
        var path = Path.Combine(Folder, "development-accounts.json");
        List<DevelopmentAccount> accounts;
        if (File.Exists(path))
            accounts = JsonSerializer.Deserialize<List<DevelopmentAccount>>(await File.ReadAllTextAsync(path, cancellationToken))!;
        else
        {
            accounts = new() { new("pr11.admin", "Admin", "Dev!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(9))),
                new("pr11.user", "User", "Dev!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(9))) };
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true }), cancellationToken);
        }
        foreach (var account in accounts)
        {
            var role = await roles.FindByNameAsync(account.Role, cancellationToken);
            if (role is null) { role = new AdminRole { RoleName = account.Role }; roles.Add(role); }
            if (await users.FindByLoginAsync(account.Login, cancellationToken) is not null) continue;
            var user = new AdminUser { Login = account.Login, Role = role, IsActive = true };
            user.PasswordHash = hasher.HashPassword(user, account.Password);
            users.Add(user);
        }
        await users.SaveChangesAsync(cancellationToken);
    }
    public sealed record DevelopmentAccount(string Login, string Role, string Password);
}
