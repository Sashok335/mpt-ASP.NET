using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/roles")]
public sealed class RolesController(IService<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto> service)
    : CrudController<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>(service)
{
    protected override int GetCreatedId(RoleDto dto) => dto.Id;
}
