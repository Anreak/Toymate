using DAL.Implementations;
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
using Shared.Constants;
using Shared.Dtos.ProductDtos.OutDto;
using System.Security.Claims;
using System.Text;


namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
                        ),
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        ValidateLifetime = true,
                    };
                })
                .AddGoogle(googleOptions =>
                {
                    googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
                    googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
                    googleOptions.CallbackPath = "/signin-google";
                });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("Admin", p => p.RequireClaim(ClaimTypes.Role, RoleConstant.Admin));
                options.AddPolicy("Staff", p => p.RequireClaim(ClaimTypes.Role, RoleConstant.Staff));
                options.AddPolicy("Seller", p => p.RequireClaim(ClaimTypes.Role, RoleConstant.Seller));
                options.AddPolicy("User", p => p.RequireClaim(ClaimTypes.Role, RoleConstant.User));

                options.AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());

                options.AddPolicy("AdminOrStaff", p =>
                    p.RequireAssertion(ctx =>
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Admin) ||
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Staff)));

                options.AddPolicy("SellerOrAdminOrStaff", p =>
                    p.RequireAssertion(ctx =>
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Seller) ||
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Admin) ||
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Staff)));

                options.AddPolicy("AdminOrSeller", p =>
                    p.RequireAssertion(ctx =>
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Admin) ||
                        ctx.User.HasClaim(ClaimTypes.Role, RoleConstant.Seller)));
            });

            builder.Services.AddHttpClient<IGhtkShippingService, GhtkShippingService>();

            builder.Services.AddDbContext<MarketplaceDbContext>(options =>
                options.UseMySql(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    new MySqlServerVersion(new Version(8, 0, 43))
                )
            );

            builder.Services.AddControllers().AddOData(o =>
                o.Select().Filter().OrderBy().Expand().Count().SetMaxTop(20).AddRouteComponents("odata", GetEdmModel())
            );

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "ToyMate Web API", Version = "v1" });
                options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Bearer {token}",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT"
                });
                options.MapType<IFormFile>(() => new OpenApiSchema { Type = "string", Format = "binary" });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { new OpenApiSecurityScheme { Reference = new OpenApiReference
                        { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
                });
                options.OperationFilter<BaseResponseSchemaFilter>();
            });

            var policyName = "_myAllowSpecificOrigins";
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: policyName, b =>
                {
                    b.AllowAnyOrigin().AllowAnyHeader().WithMethods("GET", "POST", "PUT", "DELETE");
                });
            });
            
            // DATABASE
            // Lấy connection string từ appsettings.json hoặc biến môi trường Docker
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<MarketplaceDbContext>(options =>
                options.UseMySql(connectionString, ServerVersion.Parse("8.0.43-mysql")));

            builder.Services.AddServices();
            Services.Utils.AutoMapperConfig.Initialize();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            var fileProviderPath = Path.Combine(app.Environment.ContentRootPath, "ProductFiles");
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(fileProviderPath),
                RequestPath = "/ProductImages"
            });

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCors(policyName);
            app.MapControllers();
            app.Run();
        }

        private static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();
            var productsEntitySet = builder.EntitySet<ProductViewOutDto>("Product");
            var getWithSellerFunction = productsEntitySet.EntityType.Collection.Function("GetWithSeller");
            getWithSellerFunction.Parameter<int>("collectionId");
            getWithSellerFunction.Parameter<int>("CategoryId");
            getWithSellerFunction.ReturnsCollection<ProductViewOutDto>();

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
