using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TecnoFix.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string NombreCompleto { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Especialidad { get; set; }

    public virtual ICollection<OrdenServicio> Ordenes { get; set; }
        = new HashSet<OrdenServicio>();
}