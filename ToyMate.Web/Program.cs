using Microsoft.AspNetCore.Authentication.Cookies;
using ToyMate.Web.Services; 
var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection("Api"));
builder.Services.AddScoped<ISessionCartService, SessionCartService>();

// Razor Pages + authorize theo Area
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Buyer", "/");
    options.Conventions.AuthorizeAreaFolder("Seller", "/", "SellerOnly");
    options.Conventions.AuthorizeAreaFolder("Staff", "/", "StaffOnly");
    options.Conventions.AuthorizeAreaFolder("Admin", "/", "AdminOnly");
});

// Cookie auth
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.LogoutPath = "/Account/Logout";
        o.AccessDeniedPath = "/Account/Login";
        o.SlidingExpiration = true;
    });

// Policies
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("SellerOnly", p => p.RequireRole("seller"));
    o.AddPolicy("StaffOnly", p => p.RequireRole("staff"));
    o.AddPolicy("AdminOnly", p => p.RequireRole("admin"));
});

builder.Services.AddSession(o =>
{
    o.Cookie.Name = "toymate_cart";
    o.IdleTimeout = TimeSpan.FromDays(7);
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
});

// HttpClient + attach JWT từ cookie
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<AuthTokenHandler>();
builder.Services.AddHttpClient<IApiClient, ApiClient>()
       .AddHttpMessageHandler<AuthTokenHandler>();

// App services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<CatalogClient>();
builder.Services.AddScoped<CartClient>();
builder.Services.AddScoped<OrderClient>();
builder.Services.AddScoped<SellerClient>();
builder.Services.AddScoped<AdminClient>();
builder.Services.AddScoped<StaffClient>();
builder.Services.AddScoped<AddressClient>();
builder.Services.AddScoped<IUrlBuilder, UrlBuilder>();
builder.Services.AddScoped<SellerProductClient>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapFallbackToPage("/Index");

app.Run();
