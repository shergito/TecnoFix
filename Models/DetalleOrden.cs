using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TecnoFix.Models;

public class DetalleOrden
{
    public int Id { get; set; }

    public int OrdenServicioId { get; set; }

    public virtual OrdenServicio OrdenServicio { get; set; }
        = null!;

    public int ServicioId { get; set; }

    public virtual Servicio Servicio { get; set; } = null!;

    [Range(1, 100)]
    public int Cantidad { get; set; } = 1;

    // Precision financiera - ODS 8
    [Range(typeof(decimal), "0", "99999.99",
    ParseLimitsInInvariantCulture = true,
    ErrorMessage = "Ingrese un precio unitario valido.")]
public decimal PrecioUnitario { get; set; }

    [NotMapped]
    public decimal Subtotal => Cantidad * PrecioUnitario;
}