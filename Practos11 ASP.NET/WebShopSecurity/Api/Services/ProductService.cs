using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class ProductService(
        IRepository<AdminProduct> repository,
        IMapper mapper,
        IRepository<AdminCategory> categoryRepository)
    : Service<AdminProduct, ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>(repository, mapper)
{
    protected override int GetId(AdminProduct entity) => entity.ProductID;

    protected override async Task<ServiceError?> ValidateAsync(AdminProduct entity, CancellationToken cancellationToken)
    {
        if (!await categoryRepository.ExistsAsync(entity.CategoryID, cancellationToken))
            return new(ServiceErrorKind.NotFound, "Связанная запись Category не найдена.");
        return null;
    }
}
