using Microsoft.EntityFrameworkCore;
using DatumBlog.Domain.Entities;


namespace DatumBlog.Data.Ef;


public class BlogDb : DbContext
{
    public BlogDb(DbContextOptions<BlogDb> opt) : base(opt) { }


    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();


    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserName).IsRequired().HasMaxLength(80);
            e.HasIndex(x => x.UserName).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
        });
        mb.Entity<Post>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(160);
            e.Property(x => x.Content).IsRequired();
            e.Property(x => x.PublishedAt).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            e.HasOne(p => p.Author).WithMany(u => u.Posts).HasForeignKey(p => p.AuthorId);
        });
    }
}