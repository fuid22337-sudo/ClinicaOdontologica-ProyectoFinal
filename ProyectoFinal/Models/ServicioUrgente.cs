using ProyectoFinal.Services;

namespace ProyectoFinal.Models;

/// <summary>
/// Modalidad de atención urgente con recargo configurado en appsettings.json.
/// </summary>
public sealed class ServicioUrgente(decimal precioBase, ConfiguracionAplicacion configuracion,
    int cantidadInsumos = 1, bool esClienteFrecuente = false)
    : Servicio(precioBase, configuracion, cantidadInsumos, esClienteFrecuente)
{
    /// <inheritdoc />
    public override decimal CalcularSubtotal()
    {
        decimal brutoConRecargo = PrecioBase * CantidadInsumos * (1m + Configuracion.RecargoUrgente);
        return AplicarDescuentosEscalonados(brutoConRecargo);
    }
}