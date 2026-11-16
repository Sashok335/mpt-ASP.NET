using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/cartitems")]
public sealed class CartItemsController(IService<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto> service)
    : CrudController<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>(service)
{
    protected override int GetCreatedId(CartItemDto dto) => dto.Id;
}
