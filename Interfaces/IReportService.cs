using TecnoFix.ViewModels;

namespace TecnoFix.Interfaces;

public interface IReportService
{
    byte[] GenerarExcelOrdenes(List<ReporteOrdenDto> ordenes);
    byte[] GenerarPdfOrdenes(List<ReporteOrdenDto> ordenes);
}
