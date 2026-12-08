namespace ProyectoFinal.Models;

public sealed class ServicioGarantia(decimal precioBase, decimal tasaImpuesto)
    : Servicio(precioBase, tasaImpuesto)
{
    public override decimal CalcularCosto(bool aplicaGarantia = false) => aplicaGarantia
        ? 0m
        : decimal.Round(PrecioBase * (1 + TasaImpuesto), 2, MidpointRounding.AwayFromZero);
}
