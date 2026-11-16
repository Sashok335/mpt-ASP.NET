using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class CartItemService(
        IRepository<AdminCartItem> repository,
        IMapper mapper,
        IRepository<AdminCart> cartRepository,
        IRepository<AdminProduct> productRepository)
    : Service<AdminCartItem, CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>(repository, mapper)
{
    protected override int GetId(AdminCartItem entity) => entity.CartItemID;

    protected override async Task<ServiceError?> ValidateAsync(AdminCartItem entity, CancellationToken cancellationToken)
    {
        if (!await cartRepository.ExistsAsync(entity.CartID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись Cart не найдена.");
        if (!await productRepository.ExistsAsync(entity.ProductID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись Product не найдена.");
        return null;
    }
}
