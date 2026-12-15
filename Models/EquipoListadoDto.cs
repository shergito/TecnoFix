namespace TecnoFix.Models;

public class EquipoListadoDto
{
    public int Id { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string? NumeroSerie { get; set; }

    public string Cliente { get; set; } = string.Empty;
}