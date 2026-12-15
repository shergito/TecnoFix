using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Repositories;

public class ServicioRepository
    : Repository<Servicio>, IServicioRepository
{
    public ServicioRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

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
    public async Task<ServicioFiltroViewModel> FiltrarAsync(
        ServicioFiltroViewModel filtro)
    {
        // Consulta de solo lectura

        var consulta = _dbSet.AsNoTracking();

        // Busqueda por nombre

        if (!string.IsNullOrWhiteSpace(filtro.Buscar))
        {
            var texto = filtro.Buscar.Trim();

            consulta = consulta.Where(s =>
                EF.Functions.ILike(
                    s.Nombre, $"%{texto}%"));
        }

        // Filtro por precio minimo

        if (filtro.PrecioMinimo.HasValue)
        {
            consulta = consulta.Where(s =>
                s.Precio >= filtro.PrecioMinimo.Value);
        }

        // Filtro por precio maximo

        if (filtro.PrecioMaximo.HasValue)
        {
            consulta = consulta.Where(s =>
                s.Precio <= filtro.PrecioMaximo.Value);
        }

        // Filtro por estado

        if (filtro.Activo.HasValue)
        {
            consulta = consulta.Where(s =>
                s.Activo == filtro.Activo.Value);
        }

        // Ordenamiento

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

        // Total de registros filtrados

        filtro.TotalRegistros =
            await consulta.CountAsync();

        // Control de paginacion

        filtro.TamanoPagina = 5;

        filtro.Pagina = Math.Clamp(
            filtro.Pagina,
            1,
            Math.Max(1, filtro.TotalPaginas));

        // Ejecutar consulta paginada

        filtro.Servicios = await consulta
            .Skip((filtro.Pagina - 1)
                * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .ToListAsync();

        return filtro;
    }
}