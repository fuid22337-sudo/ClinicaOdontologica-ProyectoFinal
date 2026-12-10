using ProyectoFinal.Services;

namespace ProyectoFinal.Models;

/// <summary>
/// Modalidad estándar sin recargo adicional, sujeta a descuentos escalonados.
/// </summary>
public sealed class ServicioEstandar(decimal precioBase, ConfiguracionAplicacion configuracion,
    int cantidadInsumos = 1, bool esClienteFrecuente = false)
    : Servicio(precioBase, configuracion, cantidadInsumos, esClienteFrecuente)
{
    /// <inheritdoc />
    public override decimal CalcularSubtotal() =>
        AplicarDescuentosEscalonados(PrecioBase * CantidadInsumos);
}