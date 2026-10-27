using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class OrderService(
        IRepository<AdminOrder> repository,
        IMapper mapper,
        IRepository<AdminUser> userRepository)
    : Service<AdminOrder, OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>(repository, mapper)
{
    protected override int GetId(AdminOrder entity) => entity.OrderID;

    protected override async Task<ServiceError?> ValidateAsync(AdminOrder entity, CancellationToken cancellationToken)
    {
        if (!await userRepository.ExistsAsync(entity.UserID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись User не найдена.");
        return null;
    }
}
