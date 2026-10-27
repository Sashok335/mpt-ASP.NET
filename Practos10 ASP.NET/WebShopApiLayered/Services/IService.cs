namespace WebShopApi.Services;

public interface IService<TRead, in TCreate, in TUpdate, in TPatch>
{
    Task<ServiceResult<PageResult<TRead>>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<ServiceResult<TRead>> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ServiceResult<TRead>> CreateAsync(TCreate dto, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> UpdateAsync(int id, TUpdate dto, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> PatchAsync(int id, TPatch dto, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken);
}
