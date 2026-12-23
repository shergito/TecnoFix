using System.ComponentModel.DataAnnotations;

namespace TecnoFix.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingrese su correo.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese su contraseña.")]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Recordar sesión")]
    public bool Recordar { get; set; }
}
