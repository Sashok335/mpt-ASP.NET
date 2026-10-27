using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class CartService(
        IRepository<AdminCart> repository,
        IMapper mapper,
        IRepository<AdminUser> userRepository)
    : Service<AdminCart, CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>(repository, mapper)
{
    protected override int GetId(AdminCart entity) => entity.CartID;

    protected override async Task<ServiceError?> ValidateAsync(AdminCart entity, CancellationToken cancellationToken)
    {
        if (!await userRepository.ExistsAsync(entity.UserID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись User не найдена.");
        return null;
    }
}
