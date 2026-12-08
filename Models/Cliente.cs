using System.ComponentModel.DataAnnotations;

namespace TecnoFix.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Phone]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress, StringLength(100)]
    public string? Correo { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    public virtual ICollection<Equipo> Equipos { get; set; }
        = new HashSet<Equipo>();
}