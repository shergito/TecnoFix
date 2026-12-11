using System.ComponentModel.DataAnnotations;

namespace TecnoFix.Models;

public class Servicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    // Precision financiera - ODS 8
    [Range(typeof(decimal), "0", "99999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Ingrese un precio valido.")]
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true;

    public virtual ICollection<DetalleOrden> Detalles { get; set; }
        = new HashSet<DetalleOrden>();
}