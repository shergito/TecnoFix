using TecnoFix.Models;

namespace TecnoFix.Interfaces;

public interface IEquipoRepository
    : IRepository<Equipo>
{
    Task<List<EquipoListadoDto>> ObtenerListadoAsync();
}