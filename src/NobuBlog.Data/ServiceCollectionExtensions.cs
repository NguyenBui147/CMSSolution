using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NobuBlog.Core.SeedWorks;
using NobuBlog.Data.SeedWorks;
using System.Linq;

namespace NobuBlog.Data
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<NobuBlogContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped(typeof(IRepository<,>), typeof(RepositoryBase<,>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            var repositoryTypes = typeof(ServiceCollectionExtensions).Assembly.GetTypes()
                .Where(x => x.IsClass && !x.IsAbstract && !x.IsGenericType
                    && x.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRepository<,>)));

            foreach (var service in repositoryTypes)
            {
                var allInterfaces = service.GetInterfaces();
                var directInterface = allInterfaces.Except(allInterfaces.SelectMany(t => t.GetInterfaces())).FirstOrDefault();
                if (directInterface != null)
                {
                    services.Add(new ServiceDescriptor(directInterface, service, ServiceLifetime.Scoped));
                }
            }

            return services;
        }
    }
}
