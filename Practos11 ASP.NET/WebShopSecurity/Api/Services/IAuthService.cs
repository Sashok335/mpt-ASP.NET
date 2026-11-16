using WebShopApi.Dtos;

namespace WebShopApi.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken);
}

public interface IUserService : IService<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>
{
    Task<ServiceResult<bool>> PatchProfileAsync(int id, PatchProfileDto dto, CancellationToken cancellationToken);
}
