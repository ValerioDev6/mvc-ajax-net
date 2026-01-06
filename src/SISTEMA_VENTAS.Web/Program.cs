using Microsoft.AspNetCore.Authentication.Cookies;
using SISTEMA_VENTAS.BLL.Extensions;
using SISTEMA_VENTAS.DAL.Extensions;
using SISTEMA_VENTAS.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DependencyInjection DAL
builder.Services.AddDataAccessLayer(builder.Configuration);

// DependencyInjection BLL
builder.Services.AddBusinessLogicLayer();

// Mapster
builder.Services.AddMapsterConfiguration();

// Authenticaction

builder
    .Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option =>
    {
        option.LoginPath = "/Auth/Login";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

// app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
//     .WithStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Auth}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
