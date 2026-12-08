using System.ComponentModel.DataAnnotations;

namespace TecnoFix.Models;

public class Equipo
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Tipo { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Marca { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(100)]
    public string? NumeroSerie { get; set; }

    // Clave foranea
    public int ClienteId { get; set; }

    // Propiedad de navegacion
    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<OrdenServicio> Ordenes { get; set; }
        = new HashSet<OrdenServicio>();
}