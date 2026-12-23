using TecnoFix.Models;
using TecnoFix.ViewModels;

namespace TecnoFix.Interfaces;

public interface IReporteRepository
{
    Task<List<ResumenOrdenDto>>
        ObtenerResumenOrdenesAsync();

    Task<List<Cliente>>
        ObtenerClientesConOrdenesPendientesAsync();

    Task<List<ReporteOrdenDto>>
        ObtenerOrdenesParaReporteAsync();

    Task<List<GraficoDatoDto>>
        ObtenerDatosGraficoAsync();
}