namespace ProyectoFinal.Services;

/// <summary>
/// Contiene los parámetros operativos globales cargados desde appsettings.json.
/// </summary>
public sealed class ConfiguracionAplicacion
{
    /// <summary>Nombre comercial del establecimiento.</summary>
    public string NombreClinica { get; set; } = "Clínica Odontológica Sonrisa Integral";

    /// <summary>Tasa de impuesto aplicable (ejemplo: 0.16 para 16%).</summary>
    public decimal TasaImpuesto { get; set; } = 0.16m;

    /// <summary>Código de moneda vigente (ejemplo: MXN, USD).</summary>
    public string Moneda { get; set; } = "MXN";

    /// <summary>Hora de apertura en formato HH:mm.</summary>
    public string HorarioApertura { get; set; } = "08:00";

    /// <summary>Hora de cierre en formato HH:mm.</summary>
    public string HorarioCierre { get; set; } = "20:00";

    /// <summary>Porcentaje de recargo adicional para servicios urgentes.</summary>
    public decimal RecargoUrgente { get; set; } = 0.20m;

    /// <summary>Porcentaje de descuento por volumen de insumos aplicados.</summary>
    public decimal DescuentoVolumen { get; set; } = 0.10m;

    /// <summary>Cantidad mínima de insumos para activar el descuento por volumen.</summary>
    public int UmbralVolumen { get; set; } = 3;

    /// <summary>Porcentaje de descuento para clientes frecuentes.</summary>
    public decimal DescuentoClienteFrecuente { get; set; } = 0.05m;

    /// <summary>Código del idioma inicial de la interfaz ("es" o "en").</summary>
    public string IdiomaPorDefecto { get; set; } = "es";

    /// <summary>Cadena de conexión hacia Microsoft SQL Server.</summary>
    public string CadenaConexion { get; set; } = string.Empty;
}