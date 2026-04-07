using E_Commerce.Core.Contracts.ServicesContracts;
using E_Commerce.Core.Dtos;
using E_Commerce.Core.Services;
using E_Commerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Core
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Extension method to add core services to the service collection.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            //ToDO: Add core services here, such as domain services, application services, etc.

            services.AddTransient<IAccountService, AccountService>();


            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
            return services;
        }
    }
}
