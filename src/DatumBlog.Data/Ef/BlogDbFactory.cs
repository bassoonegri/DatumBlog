using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DatumBlog.Data.Ef;

public class BlogDbFactory : IDesignTimeDbContextFactory<BlogDb>
{
    public BlogDb CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<BlogDb>()
            .UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Projetos;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;")
            .Options;
        return new BlogDb(opts);
    }
}
