namespace TecnoFix.Models;

public class ResumenOrdenDto
{
    public EstadoOrden Estado { get; set; }

    public int Cantidad { get; set; }

    public decimal Total { get; set; }

    public decimal Promedio { get; set; }
}