
using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Implementations;
using Services.Interfaces;
using Services.DependencyInjection;
using AutoMapper;

namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<MarketplaceDbContext>(options =>
            options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
            new MySqlServerVersion(new Version(8, 0, 43))));

            Services.Utils.AutoMapperConfig.Initialize();
            // Register the data access object (DAO)
            builder.Services.AddScoped<CartitemDAO>();
            builder.Services.AddScoped<ProductDAO>();
            builder.Services.AddScoped<CategoryDAO>();
            builder.Services.AddScoped<DiscountDAO>();
            builder.Services.AddScoped<ProductcollectionDAO>();
            builder.Services.AddScoped<ProductimageDAO>();
            builder.Services.AddScoped<ReviewDAO>();
            builder.Services.AddScoped<SellerfinancialDAO>();
            builder.Services.AddScoped<UseraddressDAO>();
            builder.Services.AddScoped<SellerDAO>();
            builder.Services.AddScoped<UserDAO>();
            // Register the CartItemService, mapping the interface to the implementation
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IDiscountService, DiscountService>();
            builder.Services.AddScoped<IProductCollectionService, ProductCollectionService>();
            builder.Services.AddScoped<IProductImageService, ProductImageService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<ISellerFinancialService, SellerFinancialService>();
            builder.Services.AddScoped<IUserAddressService, UserAddressService>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddServices();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
