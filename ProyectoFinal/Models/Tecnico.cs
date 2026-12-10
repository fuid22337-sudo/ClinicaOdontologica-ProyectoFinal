namespace ProyectoFinal.Models;

/// <summary>
/// Representa a un especialista u odontólogo activo de la clínica.
/// </summary>
public sealed class Tecnico
{
    /// <summary>Identificador único del especialista.</summary>
    public int Id { get; set; }

    /// <summary>Nombre completo del especialista.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <inheritdoc />
    public override string ToString() => Nombre;
}