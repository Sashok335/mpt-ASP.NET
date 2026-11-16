using AutoMapper;
using Microsoft.AspNetCore.Identity;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;
using WebShopApi.Security;

namespace WebShopApi.Services;

public sealed class AuthService(IUserRepository users, IRoleRepository roles,
    IPasswordHasher<AdminUser> hasher, IMapper mapper, IJwtIssuer jwt) : IAuthService
{
    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken)
    {
        if (await users.FindByLoginAsync(dto.Login, cancellationToken) is not null)
            return ServiceResult<AuthResponseDto>.Failure(new(ServiceErrorKind.Conflict, "Такой логин уже занят."));
        var role = await roles.FindByNameAsync("User", cancellationToken);
        if (role is null)
            return ServiceResult<AuthResponseDto>.Failure(new(ServiceErrorKind.Conflict, "Роль User не настроена в базе."));
        var user = mapper.Map<AdminUser>(dto);
        user.RoleID = role.RoleID;
        user.Role = role;
        users.Add(user);
        try { await users.SaveChangesAsync(cancellationToken); }
        catch (PersistenceConflictException ex)
        {
            return ServiceResult<AuthResponseDto>.Failure(new(ServiceErrorKind.Conflict, ex.Message));
        }
        return SignedIn(user);
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken)
    {
        var user = await users.FindByLoginAsync(dto.Login, cancellationToken);
        var verification = PasswordVerificationResult.Failed;
        if (user is not null)
        {
            try { verification = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password); }
            catch (FormatException) { /* Legacy placeholder is not an Identity password hash. */ }
        }
        if (user is null || !user.IsActive || user.Role is null || verification == PasswordVerificationResult.Failed)
            return ServiceResult<AuthResponseDto>.Failure(new(ServiceErrorKind.Unauthorized, "Неверный логин или пароль либо учётная запись отключена."));
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, dto.Password);
            await users.SaveChangesAsync(cancellationToken);
        }
        return SignedIn(user);
    }

    private ServiceResult<AuthResponseDto> SignedIn(AdminUser user)
    {
        var (token, expires) = jwt.Issue(user);
        return ServiceResult<AuthResponseDto>.Success(new(token, expires, mapper.Map<UserDto>(user)));
    }
}
