using DatumBlog.Domain.Abstractions;
using DatumBlog.Domain.Entities;

namespace DatumBlog.Tests.Fakes;

public class InMemoryPostRepository : IPostRepository
{
    private readonly List<Post> _posts = new();
    private int _id = 1;

    public Task<Post?> GetAsync(int id)
        => Task.FromResult(_posts.FirstOrDefault(p => p.Id == id));

    public Task<List<Post>> ListAsync()
        => Task.FromResult(_posts.OrderByDescending(p => p.PublishedAt).ToList());

    public Task<Post> AddAsync(Post post)
    {
        post.Id = _id++;
        _posts.Add(post);
        return Task.FromResult(post);
    }

    public Task<Post> UpdateAsync(Post post)
    {
        var idx = _posts.FindIndex(p => p.Id == post.Id);
        if (idx >= 0) _posts[idx] = post;
        return Task.FromResult(post);
    }

    public Task<bool> DeleteAsync(Post post)
    {
        var ok = _posts.RemoveAll(p => p.Id == post.Id) > 0;
        return Task.FromResult(ok);
    }
}
