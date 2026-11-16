using WebShopApi.Models;

namespace WebShopApi.Repositories;

public interface IUserRepository : IRepository<AdminUser>
{
    Task<AdminUser?> FindByLoginAsync(string login, CancellationToken cancellationToken);
}

public interface IRoleRepository : IRepository<AdminRole>
{
    Task<AdminRole?> FindByNameAsync(string name, CancellationToken cancellationToken);
}
