namespace ProyectoFinal.Models;

/// <summary>
/// Representa a un paciente (sujeto de atención) vinculado a un cliente titular.
/// </summary>
public sealed class Paciente
{
    /// <summary>Identificador único del paciente.</summary>
    public int Id { get; set; }

    /// <summary>Nombre completo del paciente.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Alergias, antecedentes médicos o notas clínicas relevantes.</summary>
    public string NotasClinicas { get; set; } = string.Empty;

    /// <summary>Identificador del cliente titular responsable.</summary>
    public int IdCliente { get; set; }

    /// <summary>Indica si el paciente está activo (baja lógica).</summary>
    public bool Activo { get; set; } = true;

    /// <summary>Devuelve el nombre del paciente para visualización en controles.</summary>
    public override string ToString() => Nombre;
}