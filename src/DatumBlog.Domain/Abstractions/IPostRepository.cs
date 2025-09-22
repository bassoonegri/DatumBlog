using DatumBlog.Domain.Entities;


namespace DatumBlog.Domain.Abstractions;


public interface IPostRepository
{
    Task<Post?> GetAsync(int id);
    Task<List<Post>> ListAsync();
    Task<Post> AddAsync(Post post);
    Task<Post> UpdateAsync(Post post);
    Task<bool> DeleteAsync(Post post);
}