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

// Repositorio generico

builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>));

// Repositorios especializados

builder.Services.AddScoped<
    IServicioRepository,
    ServicioRepository>();

builder.Services.AddScoped<
    IReporteRepository,
    ReporteRepository>();
    
    builder.Services.AddScoped<
    IEquipoRepository,
    EquipoRepository>();
    

// Configuracion de Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();
// Poblado de datos de demostracion

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("SeedDemoData"))
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DataSeeder.SeedAsync(context);
}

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