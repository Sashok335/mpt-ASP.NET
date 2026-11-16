using AutoMapper;
using WebShopApi.Dtos;
using WebShopApi.Models;
using WebShopApi.Repositories;

namespace WebShopApi.Services;

public sealed class RoleService(
        IRepository<AdminRole> repository,
        IMapper mapper)
    : Service<AdminRole, RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>(repository, mapper)
{
    protected override int GetId(AdminRole entity) => entity.RoleID;
}
