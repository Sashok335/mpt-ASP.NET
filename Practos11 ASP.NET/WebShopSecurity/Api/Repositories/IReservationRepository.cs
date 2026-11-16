using WebShopApi.Models;

namespace WebShopApi.Repositories;

public interface IReservationRepository : IRepository<ProductReservation>
{
    Task<ProductReservation?> GetActiveAsync(int id, CancellationToken cancellationToken);
}
