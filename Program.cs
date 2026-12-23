
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Models;
using TecnoFix.Interfaces;
using TecnoFix.Repositories;
using TecnoFix.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONFIGURACION DE CULTURA
// ==========================================

var cultura = new CultureInfo("en-US");

CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

// ==========================================
// 2. SERVICIOS MVC
// ==========================================

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ==========================================
// 3. CONEXION CON POSTGRESQL
// ==========================================

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Configure ConnectionStrings:DefaultConnection con User Secrets o una variable de entorno.");
}

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(connectionString));

// ==========================================
// 4. REPOSITORIO GENERICO
// ==========================================

builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>));

// ==========================================
// 5. REPOSITORIOS ESPECIALIZADOS
// ==========================================

builder.Services.AddScoped<
    IServicioRepository,
    ServicioRepository>();

builder.Services.AddScoped<
    IReporteRepository,
    ReporteRepository>();

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddScoped<
    IEquipoRepository,
    EquipoRepository>();

// ==========================================
// 6. ASP.NET CORE IDENTITY
// ==========================================

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(
    options =>
    {
        options.SignIn.RequireConfirmedAccount = false;

        options.User.RequireUniqueEmail = true;

        // Seguridad de contraseñas
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // Bloqueo por intentos fallidos
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ==========================================
// 7. CONFIGURACION DE COOKIES
// ==========================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/Login";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    options.LogoutPath = "/Cuenta/Logout";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.ExpireTimeSpan =
        TimeSpan.FromMinutes(30);

    options.SlidingExpiration = true;
});

// ==========================================
// 8. POLITICAS DE AUTORIZACION
// ==========================================

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SoloAdmin", policy =>
        policy.RequireRole("Admin"));

    options.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireRole("Admin", "Usuario")
            .Build();
});

// ==========================================
// 9. CONSTRUCCION DE LA APLICACION
// ==========================================

var app = builder.Build();

// ==========================================
// 10. CONFIGURACION DEL ENTORNO
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ==========================================
// 11. MIDDLEWARES
// ==========================================

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// 12. DATA SEEDING DE DEMOSTRACION
// ==========================================

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("SeedDemoData"))
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DataSeeder.SeedAsync(context);
}

// ==========================================
// 13. RUTAS MVC
// ==========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ==========================================
// 14. RAZOR PAGES
// ==========================================

app.MapRazorPages();

// ==========================================
// 15. INICIALIZACION DE IDENTITY Y ROLES
// ==========================================

await IdentitySeeder.InicializarAsync(
    app.Services,
    app.Configuration,
    app.Environment.IsDevelopment()
);

// ==========================================
// 16. EJECUTAR APLICACION
// ==========================================

app.Run();
