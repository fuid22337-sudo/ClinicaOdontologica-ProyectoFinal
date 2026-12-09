namespace ProyectoFinal.Models;

/// <summary>
/// Representa una orden de servicio o cita clínica agendada.
/// </summary>
public sealed class Cita
{
    /// <summary>Identificador único de la cita.</summary>
    public int Id { get; set; }

    /// <summary>Identificador del cliente titular.</summary>
    public int IdCliente { get; set; }

    /// <summary>Nombre completo del cliente.</summary>
    public string Cliente { get; set; } = string.Empty;

    /// <summary>Identificador del paciente atendido.</summary>
    public int IdPaciente { get; set; }

    /// <summary>Nombre completo del paciente.</summary>
    public string Paciente { get; set; } = string.Empty;

    /// <summary>Identificador del servicio odontológico.</summary>
    public int IdServicio { get; set; }

    /// <summary>Nombre del servicio aplicado.</summary>
    public string Servicio { get; set; } = string.Empty;

    /// <summary>Identificador del especialista asignado.</summary>
    public int IdTecnico { get; set; }

    /// <summary>Nombre del especialista asignado.</summary>
    public string Tecnico { get; set; } = string.Empty;

    /// <summary>Fecha y hora programada de inicio.</summary>
    public DateTime FechaHora { get; set; }

    /// <summary>Duración estimada en minutos.</summary>
    public int DuracionMinutos { get; set; } = 60;

    /// <summary>Estado operativo (Pendiente, En Proceso, Finalizada, Cancelada).</summary>
    public string Estatus { get; set; } = "Pendiente";

    /// <summary>Modalidad polimórfica del servicio (Estandar, Urgente, Garantia).</summary>
    public string TipoServicio { get; set; } = "Estandar";

    /// <summary>Observaciones clínicas y diagnóstico del especialista.</summary>
    public string Diagnostico { get; set; } = string.Empty;

    /// <summary>Cantidad de insumos o unidades aplicadas.</summary>
    public int CantidadInsumos { get; set; } = 1;

    /// <summary>Importe antes de impuestos tras aplicar recargos o descuentos.</summary>
    public decimal Subtotal { get; set; }

    /// <summary>Monto de impuesto calculado según la tasa vigente.</summary>
    public decimal Impuesto { get; set; }

    /// <summary>Importe total final de la orden de servicio.</summary>
    public decimal Total { get; set; }
}