namespace ProyectoFinal.Models;

public abstract class Servicio
{
    protected Servicio(decimal precioBase, decimal tasaImpuesto)
    {
        if (precioBase < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precioBase));
        }

        if (tasaImpuesto < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tasaImpuesto));
        }

        PrecioBase = precioBase;
        TasaImpuesto = tasaImpuesto;
    }

    public decimal PrecioBase { get; }
    public decimal TasaImpuesto { get; }

    public abstract decimal CalcularCosto(bool aplicaGarantia = false);
}
