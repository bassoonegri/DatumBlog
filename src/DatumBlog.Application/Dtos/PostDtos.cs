using DatumBlog.Domain.Entities;


namespace DatumBlog.Application.Dtos;


public record CreatePostRequest(string Title, string Content);
public record UpdatePostRequest(string? Title, string? Content);


public record PostDto(int Id, string Title, string Content, string Author, DateTime PublishedAt)
{
    public static PostDto FromEntity(Post p) => new(
    p.Id,
    p.Title,
    p.Content,
    p.Author?.UserName ?? $"user#{p.AuthorId}",
    p.PublishedAt
    );
}