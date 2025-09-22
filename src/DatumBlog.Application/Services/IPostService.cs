using DatumBlog.Application.Dtos;
using DatumBlog.Domain.Common;


namespace DatumBlog.Application.Services;


public interface IPostService
{
    Task<Result<IEnumerable<PostDto>>> ListAsync();
    Task<Result<PostDto>> GetAsync(int id);
    Task<Result<PostDto>> CreateAsync(CreatePostRequest req, int authorId);
    Task<Result<PostDto>> UpdateAsync(int id, UpdatePostRequest req, int requesterId);
    Task<Result<bool>> DeleteAsync(int id, int requesterId);
}