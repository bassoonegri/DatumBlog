using Microsoft.EntityFrameworkCore;
using DatumBlog.Domain.Entities;
using DatumBlog.Domain.Abstractions;
using DatumBlog.Data.Ef;


namespace DatumBlog.Data.Repositories;


public class PostRepository : IPostRepository
{
    private readonly BlogDb _db;
    public PostRepository(BlogDb db) => _db = db;


    public Task<Post?> GetAsync(int id)
    => _db.Posts.Include(p => p.Author).FirstOrDefaultAsync(p => p.Id == id);


    public Task<List<Post>> ListAsync()
    => _db.Posts.Include(p => p.Author).OrderByDescending(p => p.PublishedAt).ToListAsync();


    public async Task<Post> AddAsync(Post post)
    {
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return post;
    }


    public async Task<Post> UpdateAsync(Post post)
    {
        _db.Posts.Update(post);
        await _db.SaveChangesAsync();
        return post;
    }


    public async Task<bool> DeleteAsync(Post post)
    {
        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();
        return true;
    }
}