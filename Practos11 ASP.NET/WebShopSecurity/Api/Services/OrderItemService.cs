using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class OrderItemService(
        IRepository<AdminOrderItem> repository,
        IMapper mapper,
        IRepository<AdminOrder> orderRepository,
        IRepository<AdminProduct> productRepository)
    : Service<AdminOrderItem, OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>(repository, mapper)
{
    protected override int GetId(AdminOrderItem entity) => entity.OrderItemID;

    protected override async Task<ServiceError?> ValidateAsync(AdminOrderItem entity, CancellationToken cancellationToken)
    {
        if (!await orderRepository.ExistsAsync(entity.OrderID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись Order не найдена.");
        if (!await productRepository.ExistsAsync(entity.ProductID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись Product не найдена.");
        return null;
    }
}
