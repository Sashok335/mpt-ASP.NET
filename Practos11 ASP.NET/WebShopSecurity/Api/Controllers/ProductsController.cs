using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IService<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto> service)
    : CrudController<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>(service)
{
    protected override int GetCreatedId(ProductDto dto) => dto.Id;

    [AllowAnonymous, HttpGet]
    public override Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    [AllowAnonymous, HttpGet("{id:int}")]
    public override Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken) =>
        base.GetById(id, cancellationToken);
}
