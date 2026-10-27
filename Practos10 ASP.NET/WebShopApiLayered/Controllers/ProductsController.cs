using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IService<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto> service)
    : CrudController<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>(service)
{
    protected override int GetCreatedId(ProductDto dto) => dto.Id;
}
