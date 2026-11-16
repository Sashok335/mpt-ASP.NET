using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class ReservationService(
    IReservationRepository reservations,
    IRepository<AdminProduct> products,
    IRepository<AdminUser> users,
    IMapper mapper)
    : Service<ProductReservation, ReservationDto, CreateReservationDto, UpdateReservationDto, PatchReservationDto>(reservations, mapper),
      IReservationService
{
    protected override int GetId(ProductReservation entity) => entity.ReservationID;

    public override Task<ServiceResult<ReservationDto>> CreateAsync(CreateReservationDto dto, CancellationToken cancellationToken) =>
        ReserveAsync(dto, cancellationToken);

    public async Task<ServiceResult<ReservationDto>> ReserveAsync(CreateReservationDto dto, CancellationToken cancellationToken)
    {
        if (dto.Quantity <= 0)
            return ServiceResult<ReservationDto>.Failure(new(ServiceErrorKind.Validation, "Количество должно быть больше нуля."));

        var product = await products.GetByIdAsync(dto.ProductId, true, cancellationToken);
        if (product is null || !await users.ExistsAsync(dto.UserId, cancellationToken))
            return ServiceResult<ReservationDto>.Failure(new(ServiceErrorKind.NotFound, "Товар или пользователь не найден."));

        if (product.StockQuantity < dto.Quantity)
            return ServiceResult<ReservationDto>.Failure(InsufficientStock(product));

        var reservation = Mapper.Map<ProductReservation>(dto);
        reservation.Product = product;
        product.StockQuantity -= dto.Quantity;
        reservations.Add(reservation);
        try
        {
            // Product and reservation share the scoped context and are saved together.
            await reservations.SaveChangesAsync(cancellationToken);
        }
        catch (PersistenceConflictException ex)
        {
            return ServiceResult<ReservationDto>.Failure(new(ServiceErrorKind.Conflict, ex.Message));
        }

        return await GetByIdAsync(reservation.ReservationID, cancellationToken);
    }

    public async Task<ServiceResult<bool>> CancelAsync(int id, CancellationToken cancellationToken)
    {
        var reservation = await reservations.GetActiveAsync(id, cancellationToken);
        if (reservation is null)
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.NotFound, "Активный резерв не найден."));

        var stock = (long)reservation.Product.StockQuantity + reservation.Quantity;
        if (stock > int.MaxValue)
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.Conflict, "Возврат превысит допустимый остаток товара."));

        reservation.Product.StockQuantity = (int)stock;
        reservation.CancelledAt = DateTime.UtcNow;
        try
        {
            await reservations.SaveChangesAsync(cancellationToken);
        }
        catch (PersistenceConflictException ex)
        {
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.Conflict, ex.Message));
        }

        return ServiceResult<bool>.Success(true);
    }

    public override async Task<ServiceResult<bool>> UpdateAsync(int id, UpdateReservationDto dto, CancellationToken cancellationToken)
    {
        var entity = await reservations.GetActiveAsync(id, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.NotFound, "Активный резерв не найден."));

        var oldProductId = entity.ProductID;
        var oldQuantity = entity.Quantity;
        Mapper.Map(dto, entity);
        return await AdjustAsync(entity, oldProductId, oldQuantity, cancellationToken);
    }

    public override async Task<ServiceResult<bool>> PatchAsync(int id, PatchReservationDto dto, CancellationToken cancellationToken)
    {
        var entity = await reservations.GetActiveAsync(id, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.NotFound, "Активный резерв не найден."));

        var oldProductId = entity.ProductID;
        var oldQuantity = entity.Quantity;
        Mapper.Map(dto, entity);
        return await AdjustAsync(entity, oldProductId, oldQuantity, cancellationToken);
    }

    private async Task<ServiceResult<bool>> AdjustAsync(
        ProductReservation entity, int oldProductId, int oldQuantity, CancellationToken cancellationToken)
    {
        if (entity.Quantity <= 0)
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.Validation, "Количество должно быть больше нуля."));

        var oldProduct = await products.GetByIdAsync(oldProductId, true, cancellationToken);
        var newProduct = await products.GetByIdAsync(entity.ProductID, true, cancellationToken);
        if (oldProduct is null || newProduct is null || !await users.ExistsAsync(entity.UserID, cancellationToken))
            return ServiceResult<bool>.Failure(new(ServiceErrorKind.NotFound, "Товар или пользователь не найден."));

        if (oldProductId == entity.ProductID)
        {
            var stock = (long)oldProduct.StockQuantity + oldQuantity - entity.Quantity;
            if (stock < 0)
                return ServiceResult<bool>.Failure(InsufficientStock(oldProduct));

            if (stock > int.MaxValue)
                return ServiceResult<bool>.Failure(new(ServiceErrorKind.Conflict, "Возврат превысит допустимый остаток товара."));

            oldProduct.StockQuantity = (int)stock;
        }
        else
        {
            if (newProduct.StockQuantity < entity.Quantity)
                return ServiceResult<bool>.Failure(InsufficientStock(newProduct));

            var returnedStock = (long)oldProduct.StockQuantity + oldQuantity;
            if (returnedStock > int.MaxValue)
                return ServiceResult<bool>.Failure(new(ServiceErrorKind.Conflict, "Возврат превысит допустимый остаток товара."));

            oldProduct.StockQuantity = (int)returnedStock;
            newProduct.StockQuantity -= entity.Quantity;
        }

        entity.Product = newProduct;
        var error = await SaveAsync(cancellationToken);
        return error is null ? ServiceResult<bool>.Success(true) : ServiceResult<bool>.Failure(error);
    }

    public override async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await reservations.GetByIdAsync(id, true, cancellationToken);
        if (entity is null)
            return ServiceResult<bool>.Failure(Missing());

        if (entity.CancelledAt is null)
        {
            var stock = (long)entity.Product.StockQuantity + entity.Quantity;
            if (stock > int.MaxValue)
                return ServiceResult<bool>.Failure(new(ServiceErrorKind.Conflict, "Возврат превысит допустимый остаток товара."));

            entity.Product.StockQuantity = (int)stock;
        }

        reservations.Remove(entity);
        var error = await SaveAsync(cancellationToken);
        return error is null ? ServiceResult<bool>.Success(true) : ServiceResult<bool>.Failure(error);
    }

    private static ServiceError InsufficientStock(AdminProduct product) =>
        new(ServiceErrorKind.Conflict, $"Недостаточно товара для резервирования. Доступно {product.StockQuantity} шт.");
}
