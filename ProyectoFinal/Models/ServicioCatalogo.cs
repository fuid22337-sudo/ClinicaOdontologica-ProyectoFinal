namespace ProyectoFinal.Models;

public sealed class ServicioCatalogo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioBase { get; set; }

    public override string ToString() => Nombre;
}
