using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.Tests;

/// <summary>
/// Pruebas unitarias sobre reglas de negocio, cálculo polimórfico, horarios y auditoría CSV.
/// </summary>
[TestClass]
public sealed class PruebasUnitariasLogica
{
    private static ConfiguracionAplicacion ConfigBase() => new()
    {
        TasaImpuesto = 0.16m,
        RecargoUrgente = 0.20m,
        DescuentoVolumen = 0.10m,
        UmbralVolumen = 3,
        DescuentoClienteFrecuente = 0.05m,
        HorarioApertura = "08:00",
        HorarioCierre = "20:00"
    };

    [TestMethod]
    public void ServicioUrgente_ConVolumenYClienteFrecuente_CalculaRecargoYDescuentos()
    {
        ServicioUrgente servicio = new(1000m, ConfigBase(), cantidadInsumos: 3, esClienteFrecuente: true);

        // Cálculo esperado: 
        // Bruto con recargo: 1000 * 3 * 1.20 = 3600
        // Descuento volumen (10%) + Cliente frecuente (5%) = 15%
        // Subtotal: 3600 * 0.85 = 3060.00
        Assert.AreEqual(3060.00m, servicio.CalcularSubtotal());

        // Impuesto: 3060.00 * 0.16 = 489.60
        Assert.AreEqual(489.60m, servicio.CalcularImpuesto());

        // Total: 3060.00 + 489.60 = 3549.60
        Assert.AreEqual(3549.60m, servicio.CalcularCosto());
    }

    [TestMethod]
    public void ServicioGarantia_DevuelveCostoCero()
    {
        ServicioGarantia servicio = new(1500m, ConfigBase(), cantidadInsumos: 2, esClienteFrecuente: false);
        Assert.AreEqual(0m, servicio.CalcularCosto());
    }

    [TestMethod]
    public void HorarioComercial_ValidaLimitesAperturaYCierre()
    {
        ConfiguracionAplicacion config = ConfigBase();

        // 8:00 AM + 60 min = 9:00 AM (dentro del horario 08:00 - 20:00)
        Assert.IsTrue(CitaRepository.EstaDentroHorarioComercial(new DateTime(2026, 12, 10, 8, 0, 0), 60, config));

        // 7:30 AM (antes de abrir)
        Assert.IsFalse(CitaRepository.EstaDentroHorarioComercial(new DateTime(2026, 12, 10, 7, 30, 0), 60, config));

        // 19:30 PM + 60 min = 20:30 PM (termina después de cerrar)
        Assert.IsFalse(CitaRepository.EstaDentroHorarioComercial(new DateTime(2026, 12, 10, 19, 30, 0), 60, config));
    }

    [TestMethod]
    public void AuditarCsv_ToleraFilasCorruptasYSanitizaCaracteres()
    {
        string rutaTemp = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid():N}.csv");

        try
        {
            File.WriteAllLines(rutaTemp,
            [
                "Id,Nombre,PrecioBase",
                "10,Limpieza @#$ Dental,500.00", // El nombre tiene caracteres inválidos
                "abc,Fila Corrupta,-10",         // Id no numérico y precio negativo (fila corrupta)
                "10,Limpieza Dental Actualizada,650.00" // Duplicado del Id 10 (debe conservar este)
            ]);

            ResultadoAuditoriaCsv resultado = CsvService.AuditarCatalogoServicios(rutaTemp);

            // 1. Se debe conservar solo 1 registro válido (el Id 10 actualizado)
            Assert.AreEqual(1, resultado.RegistrosValidos.Count);

            ServicioCatalogo registro = resultado.RegistrosValidos[0];
            Assert.AreEqual(10, registro.Id);
            Assert.AreEqual("Limpieza Dental Actualizada", resultado.RegistrosValidos[0].Nombre); // Sanitizado y actualizado
            Assert.AreEqual(650.00m, registro.PrecioBase);

            // 2. Debe haber 1 error registrado (la fila corrupta de 'abc')
            Assert.AreEqual(1, resultado.BitacoraErrores.Count);
            StringAssert.Contains(resultado.BitacoraErrores[0], "Línea 3");
        }
        finally
        {
            // Limpieza del archivo temporal
            if (File.Exists(rutaTemp))
            {
                File.Delete(rutaTemp);
            }
        }
    }
}