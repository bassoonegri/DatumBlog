using DatumBlog.Domain.Entities;


namespace DatumBlog.Domain.Abstractions;


public interface IUserRepository
{
    Task<User?> GetByUserNameAsync(string userName);
    Task<User> AddAsync(User user);
}