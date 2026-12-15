using Microsoft.EntityFrameworkCore;
using TecnoFix.Data;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Repositories;

public class EquipoRepository
    : Repository<Equipo>, IEquipoRepository
{
    private readonly ApplicationDbContext _db;

    public EquipoRepository(
        ApplicationDbContext context)
        : base(context)
    {
        _db = context;
    }

    public async Task<List<EquipoListadoDto>>
        ObtenerListadoAsync()
    {
        return await _db.Equipos
            .AsNoTracking()
            .OrderByDescending(e => e.Id)
            .Select(e => new EquipoListadoDto
            {
                Id = e.Id,
                Tipo = e.Tipo,
                Marca = e.Marca,
                Modelo = e.Modelo,
                NumeroSerie = e.NumeroSerie,
                Cliente = e.Cliente != null
                    ? e.Cliente.Nombre
                    : "Sin propietario"
            })
            .ToListAsync();
    }
}