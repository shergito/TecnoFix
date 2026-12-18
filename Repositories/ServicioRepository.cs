
using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;

namespace TecnoFix.Repositories;

public class ServicioRepository
    : Repository<Servicio>, IServicioRepository
{
    public ServicioRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<ServicioFiltroViewModel> FiltrarAsync(
        ServicioFiltroViewModel filtro)
    {
        var consulta = _dbSet.AsNoTracking();

        // Buscar por nombre

        if (!string.IsNullOrWhiteSpace(filtro.Buscar))
        {
            var texto = filtro.Buscar.Trim();

            consulta = consulta.Where(s =>
                EF.Functions.ILike(s.Nombre, $"%{texto}%"));
        }

        // Filtrar por precio minimo

        if (filtro.PrecioMinimo.HasValue)
        {
            consulta = consulta.Where(s =>
                s.Precio >= filtro.PrecioMinimo.Value);
        }

        // Filtrar por precio maximo

        if (filtro.PrecioMaximo.HasValue)
        {
            consulta = consulta.Where(s =>
                s.Precio <= filtro.PrecioMaximo.Value);
        }

        // Filtrar por estado

        if (filtro.Activo.HasValue)
        {
            consulta = consulta.Where(s =>
                s.Activo == filtro.Activo.Value);
        }

        // Ordenar resultados

        consulta = filtro.Orden switch
        {
            "precio_asc" => consulta
                .OrderBy(s => s.Precio)
                .ThenBy(s => s.Id),

            "precio_desc" => consulta
                .OrderByDescending(s => s.Precio)
                .ThenBy(s => s.Id),

            _ => consulta
                .OrderBy(s => s.Nombre)
                .ThenBy(s => s.Id)
        };

        // Contar resultados

        filtro.TotalRegistros =
            await consulta.CountAsync();

        filtro.TamanoPagina = 5;

        filtro.Pagina = Math.Clamp(
            filtro.Pagina,
            1,
            Math.Max(1, filtro.TotalPaginas));

        // Paginacion y proyeccion a DTO

        filtro.Servicios = await consulta
            .Skip((filtro.Pagina - 1)
                * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .Select(s => new ServicioListadoDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Descripcion = s.Descripcion,
                Precio = s.Precio,
                Activo = s.Activo
            })
            .ToListAsync();

        return filtro;
    }

    // Consulta compilada de servicios activos

    private static readonly
        Func<ApplicationDbContext, Task<int>>
        ConsultaServiciosActivos =

        EF.CompileAsyncQuery(
            (ApplicationDbContext context) =>
                context.Servicios.Count(s => s.Activo));

    public Task<int> ContarActivosAsync()
    {
        return ConsultaServiciosActivos(_context);
    }
}
