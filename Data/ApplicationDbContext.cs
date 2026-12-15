using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Models;

namespace TecnoFix.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Equipo> Equipos { get; set; }
    public DbSet<Servicio> Servicios { get; set; }
    public DbSet<OrdenServicio> OrdenesServicio { get; set; }
    public DbSet<DetalleOrden> DetallesOrden { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cliente 1:N Equipos
        modelBuilder.Entity<Equipo>()
            .HasOne(e => e.Cliente)
            .WithMany(c => c.Equipos)
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Equipo 1:N Ordenes
        modelBuilder.Entity<OrdenServicio>()
            .HasOne(o => o.Equipo)
            .WithMany(e => e.Ordenes)
            .HasForeignKey(o => o.EquipoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Usuario 1:N Ordenes
        modelBuilder.Entity<OrdenServicio>()
            .HasOne(o => o.Tecnico)
            .WithMany(t => t.Ordenes)
            .HasForeignKey(o => o.TecnicoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Orden 1:N Detalles
        modelBuilder.Entity<DetalleOrden>()
            .HasOne(d => d.OrdenServicio)
            .WithMany(o => o.Detalles)
            .HasForeignKey(d => d.OrdenServicioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Servicio 1:N Detalles
        modelBuilder.Entity<DetalleOrden>()
            .HasOne(d => d.Servicio)
            .WithMany(s => s.Detalles)
            .HasForeignKey(d => d.ServicioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Precision financiera - ODS 8
        foreach (var entityType in
            modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.GetProperties()
                .Where(p =>
                    p.ClrType == typeof(decimal) ||
                    p.ClrType == typeof(decimal?));

            foreach (var property in properties)
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }
        // ACTIVIDAD: Data Seeding

modelBuilder.Entity<Servicio>().HasData(

    new Servicio
    {
        Id = -1,
        Nombre = "Formateo de computadora",
        Descripcion = "Formateo e instalacion del sistema",
        Precio = 100.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -2,
        Nombre = "Mantenimiento de laptop",
        Descripcion = "Limpieza y mantenimiento preventivo",
        Precio = 150.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -3,
        Nombre = "Diagnostico de celular",
        Descripcion = "Revision de fallas del dispositivo",
        Precio = 50.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -4,
        Nombre = "Reparacion de placa electronica",
        Descripcion = "Reparacion de componentes",
        Precio = 250.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -5,
        Nombre = "Instalacion de programas",
        Descripcion = "Instalacion de software",
        Precio = 60.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -6,
        Nombre = "Mantenimiento de Smart TV",
        Descripcion = "Revision y mantenimiento general",
        Precio = 180.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -7,
        Nombre = "Cambio de pantalla de celular",
        Descripcion = "Sustitucion de pantalla",
        Precio = 350.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -8,
        Nombre = "Recuperacion de archivos",
        Descripcion = "Recuperacion de informacion",
        Precio = 120.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -9,
        Nombre = "Limpieza interna de computadora",
        Descripcion = "Limpieza de componentes internos",
        Precio = 70.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -10,
        Nombre = "Configuracion de redes WiFi",
        Descripcion = "Instalacion y configuracion de redes",
        Precio = 90.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -11,
        Nombre = "Cambio de disco duro",
        Descripcion = "Instalacion de almacenamiento",
        Precio = 200.00m,
        Activo = true
    },

    new Servicio
    {
        Id = -12,
        Nombre = "Reparacion de impresoras",
        Descripcion = "Diagnostico y reparacion",
        Precio = 130.00m,
        Activo = false
    }
);
// Indices para optimizar consultas LINQ

modelBuilder.Entity<Servicio>()
    .HasIndex(s => s.Nombre);

modelBuilder.Entity<Servicio>()
    .HasIndex(s => s.Precio);

modelBuilder.Entity<Servicio>()
    .HasIndex(s => new { s.Activo, s.Precio });

modelBuilder.Entity<Cliente>()
    .HasIndex(c => c.Nombre);

modelBuilder.Entity<OrdenServicio>()
    .HasIndex(o => o.Estado);

modelBuilder.Entity<OrdenServicio>()
    .HasIndex(o => o.FechaIngreso);
    }
}