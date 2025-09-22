namespace DatumBlog.Domain.Entities;


public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}