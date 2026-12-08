namespace ProyectoFinal.Models;

public sealed class Tecnico
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public override string ToString() => Nombre;
}
