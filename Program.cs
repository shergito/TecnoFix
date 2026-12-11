using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Models;
using TecnoFix.Interfaces;
using TecnoFix.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configuracion del formato decimal
var cultura = new CultureInfo("en-US");

CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

// Servicios MVC
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Conexion con PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// ACTIVIDAD 6: Patron Repository
// Inyeccion de dependencias - Principio DIP
builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>));

// Configuracion de Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();