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
            services.AddScoped<CategoryDAO>();
            services.AddScoped<DiscountDAO>();
            services.AddScoped<ProductcollectionDAO>();
            services.AddScoped<ProductimageDAO>();
            services.AddScoped<ReviewDAO>();
            services.AddScoped<SellerfinancialDAO>();
            services.AddScoped<UseraddressDAO>();
            services.AddScoped<SellerDAO>();
            services.AddScoped<UserDAO>();
            services.AddScoped<VerificationTokenDAO>();

            // Register the business services
            services.AddScoped<ICartItemService, CartItemService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IDiscountService, DiscountService>();
            services.AddScoped<IProductCollectionService, ProductCollectionService>();
            services.AddScoped<IProductImageService, ProductImageService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IUserAddressService, UserAddressService>();

            services.AddScoped<IMailService, MailService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();
            return services;
        }
    }
}
