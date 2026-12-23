using System.ComponentModel.DataAnnotations;

namespace TecnoFix.ViewModels;

public class RegistroViewModel
{
    [Required(ErrorMessage = "Ingrese su correo.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese una contraseña.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Use de 8 a 128 caracteres.")]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme la contraseña.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}
