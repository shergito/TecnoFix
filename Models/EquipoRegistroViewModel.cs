using System.ComponentModel.DataAnnotations;

namespace TecnoFix.Models;

public class EquipoRegistroViewModel
{
    [Required(ErrorMessage = "Seleccione un cliente.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un cliente valido.")]
    [Display(Name = "Propietario del equipo")]
    public int? ClienteId { get; set; }

    [Required(ErrorMessage = "Seleccione el tipo de equipo.")]
    [StringLength(50)]
    [Display(Name = "Tipo de equipo")]
    public string Tipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la marca.")]
    [StringLength(50,
        ErrorMessage = "Maximo 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el modelo.")]
    [StringLength(100,
        ErrorMessage = "Maximo 100 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(100,
        ErrorMessage = "Maximo 100 caracteres.")]
    [Display(Name = "Numero de serie")]
    public string? NumeroSerie { get; set; }
}