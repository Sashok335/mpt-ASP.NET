using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/orderitems")]
public sealed class OrderItemsController(IService<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto> service)
    : CrudController<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>(service)
{
    protected override int GetCreatedId(OrderItemDto dto) => dto.Id;
}
