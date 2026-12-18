using System.ComponentModel.DataAnnotations;

namespace TecnoFix.ViewModels;

public class ClienteCreateViewModel
{
    [Required(ErrorMessage = "Ingrese el nombre completo.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el telefono.")]
    [RegularExpression(@"^[0-9]{8}$",
        ErrorMessage = "El telefono debe tener 8 digitos.")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [StringLength(100)]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [StringLength(200,
        ErrorMessage = "La direccion no puede superar los 200 caracteres.")]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }
}