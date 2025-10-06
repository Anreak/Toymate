using DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Microsoft.OpenApi.Models;
using Services.DependencyInjection;
using Services.Implementations;
using Services.Interfaces;
using Shared.Dtos.ProductDtos.OutDto;
using System.Text;

namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                };
            })
            .AddGoogle(googleOptions =>
            {
                googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"];
                googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
                googleOptions.CallbackPath = "/signin-google";
            });
            builder.Services.AddHttpClient<IGhtkShippingService, GhtkShippingService>();

            builder.Services.AddDbContext<MarketplaceDbContext>(options =>
            options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
            new MySqlServerVersion(new Version(8, 0, 43))));
            builder.Services.AddControllers().AddOData(o =>
            o.Select().Filter().OrderBy().Expand().Count().SetMaxTop(10).AddRouteComponents("odata", GetEdmModel()));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My WebApi", Version = "v1" });

                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            });
            builder.Services.AddServices();

            Services.Utils.AutoMapperConfig.Initialize();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            var fileProviderPath = Path.Combine(app.Environment.ContentRootPath, "ProductFiles");

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(fileProviderPath),

                RequestPath = "/ProductImages" // The URL path to access these files
            });

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }

        private static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();

            var productsEntitySet = builder.EntitySet<ProductViewOutDto>("Product");

            // --- CHANGE MADE HERE ---
            // 1. Get the reference to the function definition.
            var getWithSellerFunction = productsEntitySet.EntityType.Collection.Function("GetWithSeller");

            getWithSellerFunction.Parameter<int>("collectionId");
            getWithSellerFunction.Parameter<int>("CategoryId");
            getWithSellerFunction.ReturnsCollection<ProductViewOutDto>();
            // Register all entity sets for OData controllers
            builder.EntitySet<Cartitem>("CartItem");
            builder.EntitySet<Transaction>("Transaction");
            builder.EntitySet<Orderitem>("Orderitem");
            builder.EntitySet<Category>("Category");
            builder.EntitySet<Discount>("Discount");
            builder.EntitySet<Productcollection>("ProductCollection");
            builder.EntitySet<Productimage>("ProductImage");
            builder.EntitySet<Review>("Review");
            builder.EntitySet<Sellerfinancial>("SellerFinancial");
            builder.EntitySet<Useraddress>("UserAddress");
            builder.EntitySet<Province>("Province");
            builder.EntitySet<Ward>("Ward");
            builder.EntitySet<District>("District");
            builder.EntitySet<Blacklistedentry>("Blacklistedentry");
            builder.EntitySet<Chatconversation>("Chatconversation");
            builder.EntitySet<Chatmessage>("Chatmessage");
            builder.EntitySet<Customerpayment>("Customerpayment");
            builder.EntitySet<Internalbankdeposit>("Internalbankdeposit");
            builder.EntitySet<Order>("Order");
            builder.EntitySet<Payout>("Payout");
            builder.EntitySet<Refund>("Refund");
            builder.EntitySet<Sellerdetail>("Sellerdetail");
            builder.EntitySet<Sellertaxstatus>("Sellertaxstatus");
            builder.EntitySet<Shipment>("Shipment");
            builder.EntitySet<Shoppingcart>("Shoppingcart");
            builder.EntitySet<Supportticket>("Supportticket");
            builder.EntitySet<Taxreport>("Taxreport");
            return builder.GetEdmModel();
        }
    }
}
