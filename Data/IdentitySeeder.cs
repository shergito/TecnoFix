using Microsoft.AspNetCore.Identity;
using TecnoFix.Models;

namespace TecnoFix.Data;

public static class IdentitySeeder
{
    public static async Task InicializarAsync(IServiceProvider services,
        IConfiguration config, bool desarrollo)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var nombre in new[] { "Admin", "Usuario" })
        {
            if (!await roles.RoleExistsAsync(nombre))
                Verificar(await roles.CreateAsync(new IdentityRole(nombre)));
        }

        // Solo para iniciar la cuenta administrativa de la práctica local.
        if (!desarrollo) return;
        var correo = config["AdminInicial:Correo"];
        var clave = config["AdminInicial:Contrasena"];
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave))
            return;

        if ((await usuarios.GetUsersInRoleAsync("Admin")).Count > 0)
            return;

        // Nunca elevar una cuenta que ya se registró como usuario común.
        if (await usuarios.FindByEmailAsync(correo) is not null ||
            await usuarios.FindByNameAsync(correo) is not null)
            throw new InvalidOperationException("Use un correo nuevo para crear el administrador inicial.");

        var admin = new ApplicationUser { UserName = correo, Email = correo };
        Verificar(await usuarios.CreateAsync(admin, clave));
        var resultado = await usuarios.AddToRoleAsync(admin, "Admin");
        if (!resultado.Succeeded)
        {
            await usuarios.DeleteAsync(admin);
            Verificar(resultado);
        }
    }

    private static void Verificar(IdentityResult resultado)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", resultado.Errors.Select(e => e.Description)));
    }
}
