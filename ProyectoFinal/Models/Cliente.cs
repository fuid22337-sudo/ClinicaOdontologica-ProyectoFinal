namespace ProyectoFinal.Models;

/// <summary>
/// Representa a un cliente titular registrado en la clínica odontológica.
/// </summary>
public sealed class Cliente
{
    /// <summary>Identificador único del cliente.</summary>
    public int Id { get; set; }

    /// <summary>Nombre completo del cliente.</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Número telefónico de contacto.</summary>
    public string Telefono { get; set; } = string.Empty;

    /// <summary>Correo electrónico del cliente.</summary>
    public string Correo { get; set; } = string.Empty;

    /// <summary>Indica si el cliente cuenta con membresía o tarifa preferencial frecuente.</summary>
    public bool EsFrecuente { get; set; }

    /// <summary>Indica si el registro se encuentra activo (baja lógica).</summary>
    public bool Activo { get; set; } = true;

    /// <summary>Devuelve el nombre del cliente para visualización en controles.</summary>
    public override string ToString() => Nombre;
}