using System.ComponentModel.DataAnnotations;

namespace TecnoFix.Models;

public class OrdenServicio
{
    public int Id { get; set; }

    public int EquipoId { get; set; }

    public virtual Equipo Equipo { get; set; } = null!;

    // Tecnico responsable (usuario de Identity)
    public string? TecnicoId { get; set; }

    public virtual ApplicationUser? Tecnico { get; set; }

    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;

    public DateTime? FechaEntrega { get; set; }

    [Required, StringLength(500)]
    public string ProblemaReportado { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Diagnostico { get; set; }

    public EstadoOrden Estado { get; set; }
        = EstadoOrden.Pendiente;

    // Precision financiera - ODS 8
    [Range(typeof(decimal), "0", "999999.99",
    ParseLimitsInInvariantCulture = true,
    ErrorMessage = "Ingrese un total valido.")]
public decimal Total { get; set; }

    public virtual ICollection<DetalleOrden> Detalles { get; set; }
        = new HashSet<DetalleOrden>();
}