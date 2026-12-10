namespace ProyectoFinal.Models;

/// <summary>
/// Representa un tratamiento o servicio odontológico dentro del catálogo clínico.
/// </summary>
public sealed class ServicioCatalogo
{
    /// <summary>Identificador único del servicio.</summary>
    public int Id { get; set; }

    /// <summary>Nombre descriptivo del tratamiento odontológico.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Tarifa base unitaria antes de recargos, descuentos o impuestos.</summary>
    public decimal PrecioBase { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{Nombre} ({PrecioBase:C})";
}