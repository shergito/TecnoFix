using System.ComponentModel.DataAnnotations;

namespace TecnoFix.ViewModels;

public class ServicioCreateViewModel
{
    [Required(ErrorMessage = "Ingrese el nombre del servicio.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    [Display(Name = "Nombre del servicio")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300,
        ErrorMessage = "La descripcion no puede superar los 300 caracteres.")]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "Ingrese el precio del servicio.")]
    [Range(typeof(decimal), "0.01", "99999.99",
        ErrorMessage = "El precio debe ser mayor a cero y no superar Bs. 99999.99.")]
    [Display(Name = "Precio en bolivianos")]
    public decimal? Precio { get; set; }

    [Display(Name = "Servicio activo")]
    public bool Activo { get; set; } = true;
}