using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebShopApi.Data;

namespace WebShopApi.Repositories;

public abstract class Repository<TEntity>(WebShopDbContext context) : IRepository<TEntity>
    where TEntity : class
{
    protected DbSet<TEntity> Entities => context.Set<TEntity>();
    protected abstract Expression<Func<TEntity, int>> Key { get; }
    protected virtual IQueryable<TEntity> ReadQuery => Entities;

    public async Task<EntityPage<TEntity>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var count = await Entities.CountAsync(cancellationToken);
        var items = await ReadQuery.AsNoTracking()
            .OrderBy(Key)
            .Skip((int)(((long)page - 1) * pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new(items, count);
    }

    public Task<TEntity?> GetByIdAsync(int id, bool tracking, CancellationToken cancellationToken)
    {
        var query = tracking ? ReadQuery : ReadQuery.AsNoTracking();
        return query.SingleOrDefaultAsync(ById(id), cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken) =>
        Entities.AnyAsync(ById(id), cancellationToken);

    public void Add(TEntity entity) => Entities.Add(entity);

    public void Remove(TEntity entity) => Entities.Remove(entity);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new PersistenceConflictException("Данные уже изменены другим запросом. Обновите запись и повторите операцию.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 or 2601 or 2627 })
        {
            throw new PersistenceConflictException("Операция нарушает уникальность или связь записей в базе данных.", ex);
        }
    }

    private Expression<Func<TEntity, bool>> ById(int id)
    {
        var key = Key;
        return Expression.Lambda<Func<TEntity, bool>>(
            Expression.Equal(key.Body, Expression.Constant(id)), key.Parameters);
    }
}
