using Microsoft.EntityFrameworkCore;
using DatumBlog.Domain.Entities;
using DatumBlog.Domain.Abstractions;
using DatumBlog.Data.Ef;


namespace DatumBlog.Data.Repositories;


public class UserRepository : IUserRepository
{
    private readonly BlogDb _db;
    public UserRepository(BlogDb db) => _db = db;


    public Task<User?> GetByUserNameAsync(string userName)
    => _db.Users.FirstOrDefaultAsync(u => u.UserName == userName);


    public async Task<User> AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}