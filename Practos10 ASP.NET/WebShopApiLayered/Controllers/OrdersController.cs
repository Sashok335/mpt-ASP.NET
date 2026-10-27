using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IService<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto> service)
    : CrudController<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>(service)
{
    protected override int GetCreatedId(OrderDto dto) => dto.Id;
}
