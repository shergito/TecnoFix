using Microsoft.EntityFrameworkCore;
using TecnoFix.Models;

namespace TecnoFix.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        // No insertar datos de demostracion
        // si ya existen registros.

        if (await context.Clientes.AnyAsync() ||
            await context.Equipos.AnyAsync() ||
            await context.OrdenesServicio.AnyAsync())
        {
            return;
        }

        var servicio = await context.Servicios
            .FirstOrDefaultAsync(s => s.Id == -2);

        if (servicio == null)
        {
            return;
        }

        var nombres = new[]
        {
            "Carlos Perez",
            "Maria Lopez",
            "Juan Flores",
            "Ana Vargas",
            "Luis Garcia"
        };

        var marcas = new[]
        {
            "HP",
            "Samsung",
            "Lenovo",
            "LG",
            "Dell"
        };

        var tipos = new[]
        {
            "Laptop",
            "Celular",
            "Computadora",
            "Televisor",
            "Laptop"
        };

        var estados = new[]
        {
            EstadoOrden.Pendiente,
            EstadoOrden.EnDiagnostico,
            EstadoOrden.EnReparacion,
            EstadoOrden.Reparado,
            EstadoOrden.Entregado
        };

        for (int i = 0; i < nombres.Length; i++)
        {
            var cliente = new Cliente
            {
                Nombre = nombres[i],
                Telefono = $"7290000{i + 1}",
                Correo = $"cliente{i + 1}@example.com",
                Direccion = "Tarija"
            };

            var equipo = new Equipo
            {
                Tipo = tipos[i],
                Marca = marcas[i],
                Modelo = $"Modelo {i + 1}",
                NumeroSerie = $"DEMO-{i + 1}",
                Cliente = cliente
            };

            var orden = new OrdenServicio
            {
                Equipo = equipo,
                FechaIngreso = DateTime.UtcNow.AddDays(-i),
                ProblemaReportado = "Revision general",
                Diagnostico = "Mantenimiento preventivo",
                Estado = estados[i],
                Total = servicio.Precio,

                FechaEntrega =
                    estados[i] == EstadoOrden.Entregado
                    ? DateTime.UtcNow
                    : null
            };

            orden.Detalles.Add(new DetalleOrden
            {
                ServicioId = servicio.Id,
                Cantidad = 1,
                PrecioUnitario = servicio.Precio
            });

            context.OrdenesServicio.Add(orden);
        }

        await context.SaveChangesAsync();
    }
}