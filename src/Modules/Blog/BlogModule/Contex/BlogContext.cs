using BlogModule.Domain;
using Microsoft.EntityFrameworkCore;

namespace BlogModule.Contex;

 class BlogContext: DbContext
{
    public BlogContext(DbContextOptions<BlogContext> options) : base(options)
    {
    }
    //TODO test
    public DbSet<Post> Posts { get; set; }
    public DbSet<Category> Categories { get; set; }
     
}