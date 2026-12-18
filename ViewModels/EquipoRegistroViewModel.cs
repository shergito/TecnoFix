using System.ComponentModel.DataAnnotations;

namespace TecnoFix.ViewModels
{
    public class EquipoRegistroViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int? ClienteId { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de equipo.")]
        [StringLength(50)]
        [Display(Name = "Tipo de equipo")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la marca del equipo.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "La marca debe contener entre 2 y 50 caracteres.")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el modelo del equipo.")]
        [StringLength(80, MinimumLength = 2,
            ErrorMessage = "El modelo debe contener entre 2 y 80 caracteres.")]
        public string Modelo { get; set; } = string.Empty;

        [StringLength(100,
            ErrorMessage = "El número de serie no puede superar los 100 caracteres.")]
        [Display(Name = "Número de serie")]
        public string? NumeroSerie { get; set; }
    }
}