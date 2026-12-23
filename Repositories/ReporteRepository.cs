using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;

namespace TecnoFix.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly ApplicationDbContext _context;

    public ReporteRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    // GroupBy, Select, Count, Sum y Average

    public async Task<List<ResumenOrdenDto>>
        ObtenerResumenOrdenesAsync()
    {
        return await _context.OrdenesServicio
            .AsNoTracking()
            .GroupBy(o => o.Estado)
            .Select(g => new ResumenOrdenDto
            {
                Estado = g.Key,
                Cantidad = g.Count(),
                Total = g.Sum(o => o.Total),
                Promedio = g.Average(o => o.Total)
            })
            .OrderBy(r => r.Estado)
            .ToListAsync();
    }

    // Filtered Include

    public async Task<List<Cliente>>
        ObtenerClientesConOrdenesPendientesAsync()
    {
        return await _context.Clientes
            .AsNoTracking()

            .Where(c => c.Equipos.Any(e =>
                e.Ordenes.Any(o =>
                    o.Estado == EstadoOrden.Pendiente)))

            .Include(c => c.Equipos
                .Where(e => e.Ordenes.Any(o =>
                    o.Estado == EstadoOrden.Pendiente)))

            .ThenInclude(e => e.Ordenes
                .Where(o =>
                    o.Estado == EstadoOrden.Pendiente))

            .OrderBy(c => c.Nombre)

            .ToListAsync();
    }

    public async Task<List<ReporteOrdenDto>>
        ObtenerOrdenesParaReporteAsync()
    {
        return await _context.OrdenesServicio
            .AsNoTracking()
            .OrderByDescending(o => o.FechaIngreso)
            .Select(o => new ReporteOrdenDto
            {
                Id = o.Id,
                Cliente = o.Equipo.Cliente.Nombre,
                Equipo = o.Equipo.Tipo,
                Marca = o.Equipo.Marca,
                Modelo = o.Equipo.Modelo,
                Estado = o.Estado.ToString(),
                FechaIngreso = o.FechaIngreso,
                Total = o.Total
            })
            .ToListAsync();
    }

    public async Task<List<GraficoDatoDto>>
        ObtenerDatosGraficoAsync()
    {
        return await _context.OrdenesServicio
            .AsNoTracking()
            .GroupBy(o => o.Estado)
            .Select(g => new GraficoDatoDto
            {
                Etiqueta = g.Key.ToString(),
                Valor = g.Count()
            })
            .OrderBy(d => d.Etiqueta)
            .ToListAsync();
    }
}