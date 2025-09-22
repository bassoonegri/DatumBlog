using DatumBlog.Application.Dtos;
using DatumBlog.Domain.Entities;
using DatumBlog.Domain.Abstractions;
using DatumBlog.Domain.Common;


namespace DatumBlog.Application.Services;


public class PostService : IPostService
{
    public const string ErrorNotFound = "Post naõ localizado";
    public const string ErrorNotOwner = "Apenas o autor pode modificar o post";

    private readonly IPostRepository _posts;
    private readonly INotificationBus _bus;

    public PostService(IPostRepository posts, INotificationBus bus)
    { _posts = posts; _bus = bus; }


    public async Task<Result<IEnumerable<PostDto>>> ListAsync()
    {
        var list = await _posts.ListAsync();
        return Result<IEnumerable<PostDto>>.Ok(list.Select(PostDto.FromEntity));
    }


    public async Task<Result<PostDto>> GetAsync(int id)
    {
        var post = await _posts.GetAsync(id);
        return post is null
        ? Result<PostDto>.Error(ErrorNotFound)
        : Result<PostDto>.Ok(PostDto.FromEntity(post));
    }


    public async Task<Result<PostDto>> CreateAsync(CreatePostRequest req, int authorId)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Content))
            return Result<PostDto>.Error("Titulo e conteudo são obrigatórios");

        var post = new Post { Title = req.Title.Trim(), Content = req.Content.Trim(), AuthorId = authorId, PublishedAt = DateTime.UtcNow };
        await _posts.AddAsync(post);

        await _bus.BroadcastAsync(new { type = "new_post", id = post.Id, title = post.Title, authorId = post.AuthorId, publishedAt = post.PublishedAt });

        return Result<PostDto>.Ok(PostDto.FromEntity(post));
    }


    public async Task<Result<PostDto>> UpdateAsync(int id, UpdatePostRequest req, int requesterId)
    {
        var post = await _posts.GetAsync(id);
        if (post is null) return Result<PostDto>.Error(ErrorNotFound);
        if (post.AuthorId != requesterId) return Result<PostDto>.Error(ErrorNotOwner);


        post.Title = string.IsNullOrWhiteSpace(req.Title) ? post.Title : req.Title!.Trim();
        post.Content = string.IsNullOrWhiteSpace(req.Content) ? post.Content : req.Content!.Trim();
        await _posts.UpdateAsync(post);
        return Result<PostDto>.Ok(PostDto.FromEntity(post));
    }


    public async Task<Result<bool>> DeleteAsync(int id, int requesterId)
    {
        var post = await _posts.GetAsync(id);
        if (post is null) return Result<bool>.Error(ErrorNotFound);
        if (post.AuthorId != requesterId) return Result<bool>.Error(ErrorNotOwner);
        await _posts.DeleteAsync(post);
        return Result<bool>.Ok(true);
    }
}