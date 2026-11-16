using AutoMapper;
using WebShopApi.Security;
using WebShopApi.Dtos;
using WebShopApi.Models;

namespace WebShopApi.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AdminRole, RoleSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.RoleID));

        CreateMap<AdminRole, RoleDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.RoleID));

        CreateMap<CreateRoleDto, AdminRole>(MemberList.Destination)
            .ForMember(d => d.RoleID, o => o.Ignore())
            .ForMember(d => d.Users, o => o.Ignore());

        CreateMap<UpdateRoleDto, AdminRole>(MemberList.Destination)
            .ForMember(d => d.RoleID, o => o.Ignore())
            .ForMember(d => d.Users, o => o.Ignore());

        CreateMap<PatchRoleDto, AdminRole>(MemberList.Destination)
            .ForMember(d => d.RoleID, o => o.Ignore())
            .ForMember(d => d.Users, o => o.Ignore())
            .ForMember(d => d.RoleName, o => o.PreCondition(s => s.RoleName != null));

        CreateMap<AdminUser, UserSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.UserID));

        CreateMap<AdminUser, UserDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.UserID));

        CreateMap<CreateUserDto, AdminUser>(MemberList.Destination)
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.Carts, o => o.Ignore())
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.DisplayName, o => o.Ignore())
            .ForMember(d => d.PasswordHash, o => o.MapFrom<PasswordHashResolver<CreateUserDto>>());

        CreateMap<UpdateUserDto, AdminUser>(MemberList.Destination)
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.Carts, o => o.Ignore())
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.DisplayName, o => o.Ignore())
            .ForMember(d => d.PasswordHash, o => o.MapFrom<PasswordHashResolver<UpdateUserDto>>());

        CreateMap<PatchUserDto, AdminUser>(MemberList.Destination)
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.Carts, o => o.Ignore())
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.DisplayName, o => o.Ignore())
            .ForMember(d => d.Login, o => o.PreCondition(s => s.Login != null))
            .ForMember(d => d.RoleID, o => o.PreCondition(s => s.RoleId != null))
            .ForMember(d => d.IsActive, o => o.PreCondition(s => s.IsActive != null))
            .ForMember(d => d.PasswordHash, o =>
            {
                o.PreCondition(s => s.Password != null);
                o.MapFrom<PasswordHashResolver<PatchUserDto>>();
            });

        CreateMap<RegisterDto, AdminUser>(MemberList.Destination)
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.Carts, o => o.Ignore())
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.DisplayName, o => o.Ignore())
            .ForMember(d => d.RoleID, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.PasswordHash, o => o.MapFrom<PasswordHashResolver<RegisterDto>>());

        CreateMap<PatchProfileDto, AdminUser>(MemberList.Destination)
            .ForMember(d => d.UserID, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.Carts, o => o.Ignore())
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.DisplayName, o => o.Ignore())
            .ForMember(d => d.RoleID, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.Login, o => o.PreCondition(s => s.Login != null))
            .ForMember(d => d.PasswordHash, o =>
            {
                o.PreCondition(s => s.Password != null);
                o.MapFrom<PasswordHashResolver<PatchProfileDto>>();
            });

        CreateMap<AdminCategory, CategorySummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CategoryID));

        CreateMap<AdminCategory, CategoryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CategoryID));

        CreateMap<CreateCategoryDto, AdminCategory>(MemberList.Destination)
            .ForMember(d => d.CategoryID, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore());

        CreateMap<UpdateCategoryDto, AdminCategory>(MemberList.Destination)
            .ForMember(d => d.CategoryID, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore());

        CreateMap<PatchCategoryDto, AdminCategory>(MemberList.Destination)
            .ForMember(d => d.CategoryID, o => o.Ignore())
            .ForMember(d => d.Products, o => o.Ignore())
            .ForMember(d => d.CategoryName, o => o.PreCondition(s => s.CategoryName != null));

        CreateMap<AdminProduct, ProductSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.ProductID));

        CreateMap<AdminProduct, ProductDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.ProductID));

        CreateMap<CreateProductDto, AdminProduct>(MemberList.Destination)
            .ForMember(d => d.ProductID, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.CartItems, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.RowVersion, o => o.Ignore());

        CreateMap<UpdateProductDto, AdminProduct>(MemberList.Destination)
            .ForMember(d => d.ProductID, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.CartItems, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.RowVersion, o => o.Ignore());

        CreateMap<PatchProductDto, AdminProduct>(MemberList.Destination)
            .ForMember(d => d.ProductID, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.CartItems, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.RowVersion, o => o.Ignore())
            .ForMember(d => d.ProductName, o => o.PreCondition(s => s.ProductName != null))
            .ForMember(d => d.Price, o => o.PreCondition(s => s.Price != null))
            .ForMember(d => d.CategoryID, o => o.PreCondition(s => s.CategoryId != null))
            .ForMember(d => d.StockQuantity, o => o.PreCondition(s => s.StockQuantity != null));

        CreateMap<AdminCart, CartSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CartID));

        CreateMap<AdminCart, CartDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CartID))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems));

        CreateMap<CreateCartDto, AdminCart>(MemberList.Destination)
            .ForMember(d => d.CartID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CartItems, o => o.Ignore());

        CreateMap<UpdateCartDto, AdminCart>(MemberList.Destination)
            .ForMember(d => d.CartID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CartItems, o => o.Ignore());

        CreateMap<PatchCartDto, AdminCart>(MemberList.Destination)
            .ForMember(d => d.CartID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.CartItems, o => o.Ignore())
            .ForMember(d => d.UserID, o => o.PreCondition(s => s.UserId != null));

        CreateMap<AdminCartItem, CartItemSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CartItemID));

        CreateMap<AdminCartItem, CartItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.CartItemID));

        CreateMap<CreateCartItemDto, AdminCartItem>(MemberList.Destination)
            .ForMember(d => d.CartItemID, o => o.Ignore())
            .ForMember(d => d.Cart, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore());

        CreateMap<UpdateCartItemDto, AdminCartItem>(MemberList.Destination)
            .ForMember(d => d.CartItemID, o => o.Ignore())
            .ForMember(d => d.Cart, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore());

        CreateMap<PatchCartItemDto, AdminCartItem>(MemberList.Destination)
            .ForMember(d => d.CartItemID, o => o.Ignore())
            .ForMember(d => d.Cart, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.CartID, o => o.PreCondition(s => s.CartId != null))
            .ForMember(d => d.ProductID, o => o.PreCondition(s => s.ProductId != null))
            .ForMember(d => d.Quantity, o => o.PreCondition(s => s.Quantity != null));

        CreateMap<AdminOrder, OrderSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.OrderID))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.OrderDate));

        CreateMap<AdminOrder, OrderDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.OrderID))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.OrderDate))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));

        CreateMap<CreateOrderDto, AdminOrder>(MemberList.Destination)
            .ForMember(d => d.OrderID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.OrderDate, o => o.MapFrom(s => DateTime.UtcNow));

        CreateMap<UpdateOrderDto, AdminOrder>(MemberList.Destination)
            .ForMember(d => d.OrderID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.OrderDate, o => o.Ignore());

        CreateMap<PatchOrderDto, AdminOrder>(MemberList.Destination)
            .ForMember(d => d.OrderID, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.OrderItems, o => o.Ignore())
            .ForMember(d => d.OrderDate, o => o.Ignore())
            .ForMember(d => d.UserID, o => o.PreCondition(s => s.UserId != null))
            .ForMember(d => d.Status, o => o.PreCondition(s => s.Status != null))
            .ForMember(d => d.TotalAmount, o => o.PreCondition(s => s.TotalAmount != null));

        CreateMap<AdminOrderItem, OrderItemSummaryDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.OrderItemID));

        CreateMap<AdminOrderItem, OrderItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.OrderItemID));

        CreateMap<CreateOrderItemDto, AdminOrderItem>(MemberList.Destination)
            .ForMember(d => d.OrderItemID, o => o.Ignore())
            .ForMember(d => d.Order, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore());

        CreateMap<UpdateOrderItemDto, AdminOrderItem>(MemberList.Destination)
            .ForMember(d => d.OrderItemID, o => o.Ignore())
            .ForMember(d => d.Order, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore());

        CreateMap<PatchOrderItemDto, AdminOrderItem>(MemberList.Destination)
            .ForMember(d => d.OrderItemID, o => o.Ignore())
            .ForMember(d => d.Order, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.OrderID, o => o.PreCondition(s => s.OrderId != null))
            .ForMember(d => d.ProductID, o => o.PreCondition(s => s.ProductId != null))
            .ForMember(d => d.Quantity, o => o.PreCondition(s => s.Quantity != null))
            .ForMember(d => d.UnitPrice, o => o.PreCondition(s => s.UnitPrice != null));

        CreateMap<ProductReservation, ReservationDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.ReservationID));
        CreateMap<CreateReservationDto, ProductReservation>()
            .ForMember(d => d.ReservationID, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => DateTime.UtcNow))
            .ForMember(d => d.CancelledAt, o => o.Ignore())
            .ForMember(d => d.RowVersion, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore());
        CreateMap<UpdateReservationDto, ProductReservation>()
            .ForMember(d => d.ReservationID, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.CancelledAt, o => o.Ignore())
            .ForMember(d => d.RowVersion, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore());
        CreateMap<PatchReservationDto, ProductReservation>()
            .ForMember(d => d.ReservationID, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.CancelledAt, o => o.Ignore())
            .ForMember(d => d.RowVersion, o => o.Ignore())
            .ForMember(d => d.Product, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.UserID, o => o.PreCondition(s => s.UserId != null))
            .ForMember(d => d.ProductID, o => o.PreCondition(s => s.ProductId != null))
            .ForMember(d => d.Quantity, o => o.PreCondition(s => s.Quantity != null));
    }
}
