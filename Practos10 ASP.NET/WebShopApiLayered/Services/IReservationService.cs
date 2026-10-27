using WebShopApi.Dtos;

namespace WebShopApi.Services;

public interface IReservationService : IService<ReservationDto, CreateReservationDto, UpdateReservationDto, PatchReservationDto>
{
    Task<ServiceResult<ReservationDto>> ReserveAsync(CreateReservationDto dto, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> CancelAsync(int id, CancellationToken cancellationToken);
}
