using CloudinaryDotNet;
using DAL.Implementations;
using Microsoft.Extensions.Configuration;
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
            services.AddScoped<RoleDao>();
            services.AddScoped<WardDAO>();
            services.AddScoped<DistrictDAO>();
            services.AddScoped<ProvinceDAO>();
            services.AddScoped<VerificationTokenDAO>();
            services.AddSingleton(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var cloudName = configuration["Cloudinary:CloudName"];
                var apiKey = configuration["Cloudinary:ApiKey"];
                var apiSecret = configuration["Cloudinary:ApiSecret"];

                // Initialize the Account object
                var account = new Account(cloudName, apiKey, apiSecret);

                // Create and return the Cloudinary client
                return new Cloudinary(account);
            });

            // Add missing DAOs
            services.AddScoped<BlacklistedentryDAO>();
            services.AddScoped<ChatconversationDAO>();
            services.AddScoped<ChatmessageDAO>();
            services.AddScoped<CustomerpaymentDAO>();
            services.AddScoped<InternalbankdepositDAO>();
            services.AddScoped<OrderDAO>();
            services.AddScoped<OrderitemDAO>();
            services.AddScoped<PayoutDAO>();
            services.AddScoped<RefundDAO>();
            services.AddScoped<SellerdetailDAO>();
            services.AddScoped<SellertaxstatusDAO>();
            services.AddScoped<ShipmentDAO>();
            services.AddScoped<ShoppingcartDAO>();
            services.AddScoped<SupportticketDAO>();
            services.AddScoped<TaxreportDAO>();
            services.AddScoped<TransactionDAO>();
            services.AddScoped<SellerorderDAO>();
            services.AddScoped<UseraddressDAO>();

            // Register services
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ISellerService, SellerService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IEncryptionService, EncryptionService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IDiscountService, DiscountService>();
            services.AddScoped<IProductCollectionService, ProductCollectionService>();
            services.AddScoped<IReviewService, ReviewService>();

            // Add missing service registrations
            services.AddScoped<IBlacklistedentryService, BlacklistedentryService>();
            services.AddScoped<IChatmessageService, ChatmessageService>();
            services.AddScoped<ICustomerpaymentService, CustomerpaymentService>();
            services.AddScoped<IInternalbankdepositService, InternalbankdepositService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPayoutService, PayoutService>();
            services.AddScoped<IRefundService, RefundService>();
            services.AddScoped<IShipmentService, ShipmentService>();
            services.AddScoped<IShoppingcartService, ShoppingcartService>();
            services.AddScoped<ISupportticketService, SupportticketService>();
            services.AddScoped<ITransactionService, TransactionService>();

            services.AddScoped<IMailService, MailService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthGoogleService, AuthGoogleService>();
            return services;
        }
    }
}
