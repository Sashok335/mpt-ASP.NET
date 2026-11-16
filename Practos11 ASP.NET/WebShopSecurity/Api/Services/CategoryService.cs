using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class CategoryService(
        IRepository<AdminCategory> repository,
        IMapper mapper)
    : Service<AdminCategory, CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>(repository, mapper)
{
    protected override int GetId(AdminCategory entity) => entity.CategoryID;
}
