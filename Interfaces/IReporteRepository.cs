using TecnoFix.Models;

namespace TecnoFix.Interfaces;

public interface IReporteRepository
{
    Task<List<ResumenOrdenDto>>
        ObtenerResumenOrdenesAsync();

    Task<List<Cliente>>
        ObtenerClientesConOrdenesPendientesAsync();
}