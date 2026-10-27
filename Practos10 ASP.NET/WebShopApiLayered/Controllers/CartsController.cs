using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/carts")]
public sealed class CartsController(IService<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto> service)
    : CrudController<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>(service)
{
    protected override int GetCreatedId(CartDto dto) => dto.Id;
}
