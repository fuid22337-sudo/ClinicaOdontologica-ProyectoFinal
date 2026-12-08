namespace ProyectoFinal.Models;

public sealed class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdCliente { get; set; }
}
