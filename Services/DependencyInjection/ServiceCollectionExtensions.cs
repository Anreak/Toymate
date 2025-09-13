using DAL.Implementations;
using Microsoft.Extensions.DependencyInjection;
using Services.Implementations;
using Services.Interfaces;

namespace Services.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Register the data access layer (DAO)
            services.AddScoped<CartitemDAO>();
            services.AddScoped<ProductDAO>();

            // Register the business services
            services.AddScoped<ICartItemService, CartItemService>();
            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}
