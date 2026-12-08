namespace ProyectoFinal.Models;

public sealed class ServicioUrgente(decimal precioBase, decimal tasaImpuesto)
    : Servicio(precioBase, tasaImpuesto)
{
    public override decimal CalcularCosto(bool aplicaGarantia = false) =>
        decimal.Round(PrecioBase * 1.20m * (1 + TasaImpuesto), 2, MidpointRounding.AwayFromZero);
}
