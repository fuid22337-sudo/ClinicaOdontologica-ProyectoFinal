namespace ProyectoFinal.Models;

public sealed class Cita
{
    public int Id { get; set; }
    public int IdCliente { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public int IdPaciente { get; set; }
    public string Paciente { get; set; } = string.Empty;
    public int IdServicio { get; set; }
    public string Servicio { get; set; } = string.Empty;
    public int IdTecnico { get; set; }
    public string Tecnico { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string Estatus { get; set; } = "Pendiente";
    public decimal Precio { get; set; }
}
