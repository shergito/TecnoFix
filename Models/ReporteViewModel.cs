namespace TecnoFix.Models;

public class ReporteViewModel
{
    public List<ResumenOrdenDto> Resumen { get; set; }
        = new();

    public List<Cliente> ClientesPendientes { get; set; }
        = new();
}