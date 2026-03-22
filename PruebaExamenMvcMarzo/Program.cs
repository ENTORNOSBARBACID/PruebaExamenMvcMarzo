using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PruebaExamenMvcMarzo.Data;
using PruebaExamenMvcMarzo.Repositories;
using System.Data.SqlTypes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSession();

builder.Services.AddTransient<RepositoryCubos>();
builder.Services.AddTransient<RepositoryUsuarios>();

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

string connectionString = builder.Configuration.GetConnectionString("SqlHospitales");
builder.Services.AddDbContext<HospitalContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAuthentication
    (
        options =>
        {
            options.DefaultAuthenticateScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultSignInScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
        }
    ).AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        config =>
        {
            config.AccessDeniedPath = "/Home/ErrorAcceso";
        }
    );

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
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseAuthorization();
app.UseStaticFiles();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
