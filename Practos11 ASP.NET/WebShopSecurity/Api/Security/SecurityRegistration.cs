using System.Globalization;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using WebShopApi.Models;
using WebShopApi.Repositories;
using WebShopApi.Services;

namespace WebShopApi.Security;

public static class SecurityRegistration
{
    public static IServiceCollection AddApiSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>().Bind(configuration.GetSection("Jwt")).ValidateDataAnnotations().ValidateOnStart();
        var jwt = configuration.GetSection("Jwt").Get<JwtOptions>() ?? throw new InvalidOperationException("JWT settings are missing.");
        if (Encoding.UTF8.GetByteCount(jwt.SigningKey) < 64) throw new InvalidOperationException("Configure Jwt:SigningKey (at least 64 bytes). Development mode creates a local key automatically.");
        services.AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
        services.AddScoped(typeof(PasswordHashResolver<>));
        services.AddScoped<IJwtIssuer, JwtIssuer>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuthorizationHandler, OwnerOrAdminHandler>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = jwt.Issuer,
                ValidateAudience = true, ValidAudience = jwt.Audience,
                ValidateLifetime = true, RequireExpirationTime = true,
                ValidateIssuerSigningKey = true, RequireSignedTokens = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                NameClaimType = "name", RoleClaimType = "role", ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var idClaim = context.Principal?.FindFirst("sub")?.Value;
                    if (!int.TryParse(idClaim, out var id)) { context.Fail("Invalid user ID."); return; }
                    var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                    var user = await users.GetByIdAsync(id, false, context.HttpContext.RequestAborted);
                    if (user is null || !user.IsActive || user.Role?.RoleName != context.Principal?.FindFirst("role")?.Value)
                        context.Fail("User is inactive or their role has changed.");
                },
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.Headers.WWWAuthenticate = "Bearer";
                    await Results.Problem(statusCode: 401, title: "Требуется вход", detail: "Access-токен отсутствует, недействителен, просрочен либо учётная запись отключена.").ExecuteAsync(context.HttpContext);
                },
                OnForbidden = context => Results.Problem(statusCode: 403, title: "Доступ запрещён", detail: "Недостаточно прав или ресурс принадлежит другому пользователю.").ExecuteAsync(context.HttpContext)
            };
        });
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.AdminOnly, p => p.RequireAuthenticatedUser().RequireRole("Admin"));
            options.AddPolicy(Policies.OwnerOrAdmin, p => p.RequireAuthenticatedUser().AddRequirements(new OwnerOrAdminRequirement()));
        });
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        if (origins.Length == 0 || origins.Any(origin => origin == "*" || !Uri.TryCreate(origin, UriKind.Absolute, out _)))
            throw new InvalidOperationException("Configure explicit Cors:AllowedOrigins.");
        services.AddCors(options => options.AddPolicy("Frontend", policy => policy.WithOrigins(origins)
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders("Content-Type", "Authorization").WithExposedHeaders("X-Total-Count", "Location", "Retry-After")));
        var permits = configuration.GetValue<int>("LoginRateLimit:PermitLimit", 5);
        var seconds = configuration.GetValue<int>("LoginRateLimit:WindowSeconds", 60);
        if (permits < 1 || seconds < 1) throw new InvalidOperationException("Login rate limit must be positive.");
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("login", http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
                { PermitLimit = permits, Window = TimeSpan.FromSeconds(seconds), QueueLimit = 0, AutoReplenishment = true }));
            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
                    context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(retry.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                await Results.Problem(statusCode: 429, title: "Слишком много попыток входа", detail: "Подождите и повторите вход после Retry-After.").ExecuteAsync(context.HttpContext);
            };
        });
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "WebShop API — JWT и политики доступа", Version = "v1" });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", Description = "Введите access-токен, полученный при входе или регистрации." });
            options.OperationFilter<SwaggerAuthorizationFilter>();
        });
        return services;
    }
}
