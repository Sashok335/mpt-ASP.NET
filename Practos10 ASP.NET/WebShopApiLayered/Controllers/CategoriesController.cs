using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(IService<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto> service)
    : CrudController<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>(service)
{
    protected override int GetCreatedId(CategoryDto dto) => dto.Id;
}
