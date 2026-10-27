using Microsoft.AspNetCore.Mvc;
using WebShopApi.Dtos;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(IService<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto> service)
    : CrudController<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>(service)
{
    protected override int GetCreatedId(UserDto dto) => dto.Id;
}
