using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NobuBlog.Data;

namespace NobuBlog.Api
{
    public static class MigrationManager
    {
        public static IHost MigrateDatabase(this IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<NobuBlogContext>();
                context.Database.Migrate();
                new DataSeeder().SeedAsync(context).GetAwaiter().GetResult();
            }
            return host;
        }
    }
}
