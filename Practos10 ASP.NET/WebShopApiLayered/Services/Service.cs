using AutoMapper;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public abstract class Service<TEntity, TRead, TCreate, TUpdate, TPatch>(
    IRepository<TEntity> repository, IMapper mapper) : IService<TRead, TCreate, TUpdate, TPatch>
    where TEntity : class
{
    protected IRepository<TEntity> Repository => repository;
    protected IMapper Mapper => mapper;

    protected abstract int GetId(TEntity entity);

    protected virtual Task<ServiceError?> ValidateAsync(TEntity entity, CancellationToken cancellationToken) =>
        Task.FromResult<ServiceError?>(null);

    public async Task<ServiceResult<PageResult<TRead>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        if (page < 1 || pageSize < 1 || ((long)page - 1) * pageSize > int.MaxValue)
            return ServiceResult<PageResult<TRead>>.Failure(new(ServiceErrorKind.Validation, "Параметры page и pageSize должны задавать допустимую страницу."));

        var result = await repository.GetPageAsync(page, pageSize, cancellationToken);
        return ServiceResult<PageResult<TRead>>.Success(new(
            mapper.Map<List<TRead>>(result.Items), result.TotalCount));
    }

    public async Task<ServiceResult<TRead>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, false, cancellationToken);
        return entity is null
            ? ServiceResult<TRead>.Failure(Missing())
            : ServiceResult<TRead>.Success(mapper.Map<TRead>(entity));
    }

    public virtual async Task<ServiceResult<TRead>> CreateAsync(TCreate dto, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<TEntity>(dto);
        var error = await ValidateAsync(entity, cancellationToken);
        if (error is not null)
            return ServiceResult<TRead>.Failure(error);

        repository.Add(entity);
        error = await SaveAsync(cancellationToken);
        if (error is not null)
            return ServiceResult<TRead>.Failure(error);

        return await GetByIdAsync(GetId(entity), cancellationToken);
    }

    public virtual async Task<ServiceResult<bool>> UpdateAsync(int id, TUpdate dto, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, true, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.Failure(Missing());

        mapper.Map(dto, entity);
        return await ValidateAndSaveAsync(entity, cancellationToken);
    }

    public virtual async Task<ServiceResult<bool>> PatchAsync(int id, TPatch dto, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, true, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.Failure(Missing());

        mapper.Map(dto, entity);
        return await ValidateAndSaveAsync(entity, cancellationToken);
    }

    public virtual async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, true, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.Failure(Missing());

        repository.Remove(entity);
        var error = await SaveAsync(cancellationToken);
        return error is null ? ServiceResult<bool>.Success(true) : ServiceResult<bool>.Failure(error);
    }

    private async Task<ServiceResult<bool>> ValidateAndSaveAsync(TEntity entity, CancellationToken cancellationToken)
    {
        var error = await ValidateAsync(entity, cancellationToken) ?? await SaveAsync(cancellationToken);
        return error is null ? ServiceResult<bool>.Success(true) : ServiceResult<bool>.Failure(error);
    }

    protected async Task<ServiceError?> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await repository.SaveChangesAsync(cancellationToken);
            return null;
        }
        catch (PersistenceConflictException ex)
        {
            return new(ServiceErrorKind.Conflict, ex.Message);
        }
    }

    protected static ServiceError Missing() => new(ServiceErrorKind.NotFound, "Запись не найдена.");
}
