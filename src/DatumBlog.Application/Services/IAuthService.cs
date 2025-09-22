using DatumBlog.Application.Dtos;
using DatumBlog.Domain.Entities;
using DatumBlog.Domain.Common;


namespace DatumBlog.Application.Services;


public interface IAuthService
{
    Task<Result<User>> RegisterAsync(RegisterRequest req);
    Task<Result<string>> LoginAsync(LoginRequest req);
}