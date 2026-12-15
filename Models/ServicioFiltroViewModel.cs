namespace TecnoFix.Models;

public class ServicioFiltroViewModel
{
    public string? Buscar { get; set; }

    public decimal? PrecioMinimo { get; set; }

    public decimal? PrecioMaximo { get; set; }

    public bool? Activo { get; set; }

    public string Orden { get; set; } = "nombre";

    public int Pagina { get; set; } = 1;

    public int TamanoPagina { get; set; } = 5;

    public int TotalRegistros { get; set; }

    public int TotalPaginas =>
        (int)Math.Ceiling(
            TotalRegistros / (double)TamanoPagina);

    public List<Servicio> Servicios { get; set; }
        = new();
}