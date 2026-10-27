using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class UserService(
        IRepository<AdminUser> repository,
        IMapper mapper,
        IRepository<AdminRole> roleRepository)
    : Service<AdminUser, UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>(repository, mapper)
{
    protected override int GetId(AdminUser entity) => entity.UserID;

    protected override async Task<ServiceError?> ValidateAsync(AdminUser entity, CancellationToken cancellationToken)
    {
        if (!await roleRepository.ExistsAsync(entity.RoleID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись Role не найдена.");
        return null;
    }
}
