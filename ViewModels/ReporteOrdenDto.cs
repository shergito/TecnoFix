namespace TecnoFix.ViewModels;

public class ReporteOrdenDto
{
    public int Id { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Equipo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public decimal Total { get; set; }
}
