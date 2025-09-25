using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.AspNetCore.Mvc.Routing;
using Shared.Utilities;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();
//// Authentication
//builder.Services.AddAuthentication("Cookies")
//    .AddCookie("Cookies", opts => {
//        opts.LoginPath = "/Account/Login";
//    });
//builder.Services.AddSingleton(new SqlHelper(conn));
//builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
//builder.Services.AddScoped<IVehicleService, VehicleService>();
//builder.Services.AddScoped<IAuthService, AuthService>();

//var conn = builder.Configuration.GetConnectionString("DefaultConnection");

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();


var builder = WebApplication.CreateBuilder(args);

// 👉 Add services to the container
builder.Services.AddControllersWithViews();

// Connection String from appsettings.json
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

// 👉 Register custom helpers
builder.Services.AddSingleton(new SqlHelper(connectionString));
builder.Services.AddSingleton<CookieAuthHelper>();

// 👉 Register Repositories
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
//builder.Services.AddScoped<IAuthService, AuthRepository>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
//builder.Services.AddScoped<IAuthService, AuthService>();

// 👉 Register Services
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// 👉 Authentication + Authorization (Cookie Based)
builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(Constants.AdminRole));
    options.AddPolicy("UserOnly", policy => policy.RequireRole(Constants.UserRole));
});

var app = builder.Build();

// 👉 Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Middleware for Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();