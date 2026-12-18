namespace TecnoFix.ViewModels;

public class ClienteListadoDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public string? Direccion { get; set; }
}