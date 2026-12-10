using ProyectoFinal.Services;

namespace ProyectoFinal.Models;

/// <summary>
/// Clase base abstracta para el cálculo polimórfico de tarifas odontológicas.
/// </summary>
public abstract class Servicio
{
    /// <summary>
    /// Inicializa una instancia de servicio validando parámetros financieros.
    /// </summary>
    /// <param name="precioBase">Tarifa base unitaria del servicio.</param>
    /// <param name="configuracion">Parámetros dinámicos leídos desde appsettings.json.</param>
    /// <param name="cantidadInsumos">Cantidad de unidades o insumos aplicados.</param>
    /// <param name="esClienteFrecuente">Indica si el cliente tiene tarifa preferencial.</param>
    protected Servicio(decimal precioBase, ConfiguracionAplicacion configuracion, int cantidadInsumos = 1, bool esClienteFrecuente = false)
    {
        if (precioBase < 0) throw new ArgumentOutOfRangeException(nameof(precioBase));
        ArgumentNullException.ThrowIfNull(configuracion);
        if (cantidadInsumos <= 0) throw new ArgumentOutOfRangeException(nameof(cantidadInsumos));

        PrecioBase = precioBase;
        Configuracion = configuracion;
        CantidadInsumos = cantidadInsumos;
        EsClienteFrecuente = esClienteFrecuente;
    }

    /// <summary>Tarifa base unitaria.</summary>
    public decimal PrecioBase { get; }

    /// <summary>Configuración operativa vigente.</summary>
    public ConfiguracionAplicacion Configuracion { get; }

    /// <summary>Cantidad de insumos o piezas tratadas.</summary>
    public int CantidadInsumos { get; }

    /// <summary>Indica si aplica descuento de cliente frecuente.</summary>
    public bool EsClienteFrecuente { get; }

    /// <summary>Calcula el subtotal tras aplicar recargos y descuentos escalonados.</summary>
    public abstract decimal CalcularSubtotal();

    /// <summary>Calcula el monto de impuesto correspondiente al subtotal.</summary>
    public decimal CalcularImpuesto() =>
        decimal.Round(CalcularSubtotal() * Configuracion.TasaImpuesto, 2, MidpointRounding.AwayFromZero);

    /// <summary>Calcula el importe total final (subtotal + impuestos).</summary>
    public decimal CalcularCosto(bool aplicaGarantia = false) =>
        aplicaGarantia ? 0m : CalcularSubtotal() + CalcularImpuesto();

    /// <summary>Aplica descuentos escalonados por volumen de insumos y membresía frecuente.</summary>
    protected decimal AplicarDescuentosEscalonados(decimal importeBruto)
    {
        decimal factorDescuento = 0m;
        if (CantidadInsumos >= Configuracion.UmbralVolumen)
        {
            factorDescuento += Configuracion.DescuentoVolumen;
        }
        if (EsClienteFrecuente)
        {
            factorDescuento += Configuracion.DescuentoClienteFrecuente;
        }

        decimal totalConDescuento = importeBruto * (1m - Math.Min(factorDescuento, 0.50m));
        return decimal.Round(totalConDescuento, 2, MidpointRounding.AwayFromZero);
    }
}