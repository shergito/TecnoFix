
using System.ComponentModel.DataAnnotations;

namespace TecnoFix.ViewModels;

public class ServicioFiltroViewModel
{
    [Display(Name = "Buscar servicio")]
    [StringLength(100)]
    public string? Buscar { get; set; }

    [Display(Name = "Precio mínimo")]
    [Range(typeof(decimal), "0", "99999.99",
        ErrorMessage = "Ingrese un precio minimo valido.")]
    public decimal? PrecioMinimo { get; set; }

    [Display(Name = "Precio máximo")]
    [Range(typeof(decimal), "0", "99999.99",
        ErrorMessage = "Ingrese un precio maximo valido.")]
    public decimal? PrecioMaximo { get; set; }

    [Display(Name = "Estado del servicio")]
    public bool? Activo { get; set; }

    [Display(Name = "Ordenar por")]
    public string Orden { get; set; } = "nombre";

    // Paginacion

    public int Pagina { get; set; } = 1;

    public int TamanoPagina { get; set; } = 5;

    public int TotalRegistros { get; set; }

    public int TotalPaginas =>
        (int)Math.Ceiling(
            TotalRegistros / (double)Math.Max(1, TamanoPagina));

    // Resultados de la consulta

    public List<ServicioListadoDto> Servicios { get; set; }
        = new();
}
