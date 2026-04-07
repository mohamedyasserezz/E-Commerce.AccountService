using E_Commerce.Core.Contracts.RepositoryContracts;
using E_Commerce.Infrastructure.DbContext;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Infrastructure
{
    public static class DependencyInjection
    {

        /// <summary>
        /// Extension method to add infrastructure services to the service collection.
        /// </summary>
        /// <param name="services">The service collection to which infrastructure services will be added.</param>
        /// <param name="configuration">The application configuration.</param>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
            {
            //ToDO: Add infrastructure services here, such as database contexts, repositories, etc.

            services.AddTransient<IUserRepository, UserRepository>();

            services.AddTransient<DapperDbContext>();

            return services;
        }
    }
}
