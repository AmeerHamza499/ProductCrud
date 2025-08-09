using Microsoft.Extensions.DependencyInjection;
using ProductCrud.Services;
using ProductCrud.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Register Dapper repositories and services
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<DatabaseInitializer>();

// Add Cookie Authentication
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var databaseInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeDatabaseAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<ProductCrud.Services.ExceptionMiddleware>();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// To protect a route with Admin role middleware, use:
// app.UseWhen(context => context.Request.Path.StartsWithSegments("/products"), appBuilder =>
// {
//     appBuilder.UseMiddleware<ProductCrud.Services.AdminRoleAuthorizationMiddleware>();
// });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run(); 