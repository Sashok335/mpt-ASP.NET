using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebShopApi.Data;
using WebShopApi.Models;

namespace WebShopApi.Repositories;

public sealed class ReservationRepository(WebShopDbContext context) : Repository<ProductReservation>(context), IReservationRepository
{
    protected override Expression<Func<ProductReservation, int>> Key => e => e.ReservationID;
    protected override IQueryable<ProductReservation> ReadQuery => Entities.Include(e => e.Product).Include(e => e.User);

    public Task<ProductReservation?> GetActiveAsync(int id, CancellationToken cancellationToken) =>
        ReadQuery.SingleOrDefaultAsync(e => e.ReservationID == id && e.CancelledAt == null, cancellationToken);
}
