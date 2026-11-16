using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Mapping;
using WebShopApi.Models;
using WebShopApi.Repositories;
using WebShopApi.Services;

namespace WebShopApi;

internal static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayers(this IServiceCollection services, IConfiguration settings)
    {
        services.AddSingleton(provider => new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
            cfg.LicenseKey = settings["AutoMapper:LicenseKey"];
        }, provider.GetRequiredService<ILoggerFactory>()));
        services.AddScoped<IMapper>(provider =>
            new Mapper(provider.GetRequiredService<MapperConfiguration>(), provider.GetService));

        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRepository<AdminRole>>(p => p.GetRequiredService<IRoleRepository>());
        services.AddScoped<IService<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>, RoleService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRepository<AdminUser>>(p => p.GetRequiredService<IUserRepository>());
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IService<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>>(p => p.GetRequiredService<IUserService>());
        services.AddScoped<IRepository<AdminCategory>, CategoryRepository>();
        services.AddScoped<IService<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>, CategoryService>();
        services.AddScoped<IRepository<AdminProduct>, ProductRepository>();
        services.AddScoped<IService<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>, ProductService>();
        services.AddScoped<IRepository<AdminCart>, CartRepository>();
        services.AddScoped<IService<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>, CartService>();
        services.AddScoped<IRepository<AdminCartItem>, CartItemRepository>();
        services.AddScoped<IService<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>, CartItemService>();
        services.AddScoped<IRepository<AdminOrder>, OrderRepository>();
        services.AddScoped<IService<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>, OrderService>();
        services.AddScoped<IRepository<AdminOrderItem>, OrderItemRepository>();
        services.AddScoped<IService<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>, OrderItemService>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IReservationService, ReservationService>();
        return services;
    }
}
