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
    }
}