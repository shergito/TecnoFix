using System.Collections.Generic;
using TecnoFix.ViewModels;

namespace TecnoFix.Models;

public class ReporteViewModel
{
    public List<ResumenOrdenDto> Resumen { get; set; }
        = new List<ResumenOrdenDto>();

    public List<OrdenPendienteDto> ClientesPendientes { get; set; }
        = new List<OrdenPendienteDto>();
}
