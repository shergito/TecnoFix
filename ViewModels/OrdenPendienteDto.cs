namespace TecnoFix.ViewModels;

public class OrdenPendienteDto
{
    public string Cliente { get; set; } = string.Empty;

    public string Equipo { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Problema { get; set; } = string.Empty;

    public decimal Total { get; set; }
}