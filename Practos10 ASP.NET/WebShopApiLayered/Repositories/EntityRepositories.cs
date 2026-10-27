using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebShopApi.Data;
using WebShopApi.Models;

namespace WebShopApi.Repositories;

public sealed class RoleRepository(WebShopDbContext context) : Repository<AdminRole>(context)
{
    protected override Expression<Func<AdminRole, int>> Key => e => e.RoleID;
    protected override IQueryable<AdminRole> ReadQuery => Entities.Include(e => e.Users);
}

public sealed class UserRepository(WebShopDbContext context) : Repository<AdminUser>(context)
{
    protected override Expression<Func<AdminUser, int>> Key => e => e.UserID;
    protected override IQueryable<AdminUser> ReadQuery => Entities.Include(e => e.Role).Include(e => e.Carts).Include(e => e.Orders).AsSplitQuery();
}

public sealed class CategoryRepository(WebShopDbContext context) : Repository<AdminCategory>(context)
{
    protected override Expression<Func<AdminCategory, int>> Key => e => e.CategoryID;
    protected override IQueryable<AdminCategory> ReadQuery => Entities.Include(e => e.Products);
}

public sealed class ProductRepository(WebShopDbContext context) : Repository<AdminProduct>(context)
{
    protected override Expression<Func<AdminProduct, int>> Key => e => e.ProductID;
    protected override IQueryable<AdminProduct> ReadQuery => Entities.Include(e => e.Category);
}

public sealed class CartRepository(WebShopDbContext context) : Repository<AdminCart>(context)
{
    protected override Expression<Func<AdminCart, int>> Key => e => e.CartID;
    protected override IQueryable<AdminCart> ReadQuery => Entities.Include(e => e.User).Include(e => e.CartItems).ThenInclude(e => e.Product);
}

public sealed class CartItemRepository(WebShopDbContext context) : Repository<AdminCartItem>(context)
{
    protected override Expression<Func<AdminCartItem, int>> Key => e => e.CartItemID;
    protected override IQueryable<AdminCartItem> ReadQuery => Entities.Include(e => e.Cart).Include(e => e.Product);
}

public sealed class OrderRepository(WebShopDbContext context) : Repository<AdminOrder>(context)
{
    protected override Expression<Func<AdminOrder, int>> Key => e => e.OrderID;
    protected override IQueryable<AdminOrder> ReadQuery => Entities.Include(e => e.User).Include(e => e.OrderItems).ThenInclude(e => e.Product);
}

public sealed class OrderItemRepository(WebShopDbContext context) : Repository<AdminOrderItem>(context)
{
    protected override Expression<Func<AdminOrderItem, int>> Key => e => e.OrderItemID;
    protected override IQueryable<AdminOrderItem> ReadQuery => Entities.Include(e => e.Order).Include(e => e.Product);
}
