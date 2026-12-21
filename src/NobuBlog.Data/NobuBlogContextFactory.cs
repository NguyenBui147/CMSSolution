using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NobuBlog.Data
{
    public class NobuBlogContextFactory : IDesignTimeDbContextFactory<NobuBlogContext>
    {
        public NobuBlogContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "NobuBlog.Api"))
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var builder = new DbContextOptionsBuilder<NobuBlogContext>();
            builder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new NobuBlogContext(builder.Options);
        }
    }
}
