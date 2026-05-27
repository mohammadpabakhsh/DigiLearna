using BlogModule.Contex;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlogModule;

public static class BlogBootstrapper
{
    public static IServiceCollection InitBlogModule(this IServiceCollection services , IConfiguration config)
    {
        services.AddDbContext<BlogContext>(option =>
        {
            option.UseSqlServer(config.GetConnectionString("Blog_Context"));
        });
        return services;
    }
}