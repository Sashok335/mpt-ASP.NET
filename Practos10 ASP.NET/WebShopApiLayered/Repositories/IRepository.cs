namespace WebShopApi.Repositories;

public sealed record EntityPage<TEntity>(IReadOnlyList<TEntity> Items, int TotalCount);

public interface IRepository<TEntity> where TEntity : class
{
    Task<EntityPage<TEntity>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<TEntity?> GetByIdAsync(int id, bool tracking, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
    void Add(TEntity entity);
    void Remove(TEntity entity);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
