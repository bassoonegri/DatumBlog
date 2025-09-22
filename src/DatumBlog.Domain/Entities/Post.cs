namespace DatumBlog.Domain.Entities;


public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Content { get; set; } = default!;
    public int AuthorId { get; set; }
    public User Author { get; set; } = default!;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}