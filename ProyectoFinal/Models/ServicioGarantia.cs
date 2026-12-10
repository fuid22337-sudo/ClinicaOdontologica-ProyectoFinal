using ProyectoFinal.Services;

namespace ProyectoFinal.Models;

/// <summary>
/// Modalidad de seguimiento cubierto por garantía clínica sin costo para el paciente.
/// </summary>
public sealed class ServicioGarantia(decimal precioBase, ConfiguracionAplicacion configuracion,
    int cantidadInsumos = 1, bool esClienteFrecuente = false)
    : Servicio(precioBase, configuracion, cantidadInsumos, esClienteFrecuente)
{
    /// <inheritdoc />
    public override decimal CalcularSubtotal() => 0m;
}