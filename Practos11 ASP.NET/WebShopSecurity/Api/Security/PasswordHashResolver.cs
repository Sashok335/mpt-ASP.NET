using AutoMapper;
using Microsoft.AspNetCore.Identity;
using WebShopApi.Dtos;
using WebShopApi.Models;

namespace WebShopApi.Security;

public sealed class PasswordHashResolver<TSource>(IPasswordHasher<AdminUser> hasher)
    : IValueResolver<TSource, AdminUser, string> where TSource : IPasswordInput
{
    public string Resolve(TSource source, AdminUser destination, string member, ResolutionContext context) =>
        hasher.HashPassword(destination, source.Password!);
}
