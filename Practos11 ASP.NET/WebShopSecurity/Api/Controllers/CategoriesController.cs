using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(IService<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto> service)
    : CrudController<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>(service)
{
    protected override int GetCreatedId(CategoryDto dto) => dto.Id;

    [AllowAnonymous, HttpGet]
    public override Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default) =>
        base.GetAll(page, pageSize, cancellationToken);

    [AllowAnonymous, HttpGet("{id:int}")]
    public override Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken cancellationToken) =>
        base.GetById(id, cancellationToken);
}
