using DatumBlog.Domain.Abstractions;
using DatumBlog.Domain.Entities;

namespace DatumBlog.Tests.Fakes;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new();
    private int _id = 1;

    public Task<User?> GetByUserNameAsync(string userName)
        => Task.FromResult(_users.FirstOrDefault(u => u.UserName == userName));

    public Task<User> AddAsync(User user)
    {
        user.Id = _id++;
        _users.Add(user);
        return Task.FromResult(user);
    }
}
