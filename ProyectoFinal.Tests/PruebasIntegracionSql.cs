using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.Tests;

/// <summary>
/// Pruebas de integración reales contra SQL Server y lectura/escritura de archivos JSON.
/// </summary>
[TestClass]
public sealed class PruebasIntegracionSql
{
    private static ConfiguracionAplicacion CargarConfigReal()
    {
        // Navega desde la carpeta bin/Debug del proyecto de pruebas hasta la carpeta del proyecto principal
        string ruta = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ProyectoFinal", "appsettings.json");
        return ConfiguracionService.Cargar(Path.GetFullPath(ruta));
    }

    [TestMethod]
    public void SqlServer_DetectaTraslapeDeAgendaYPermiteHorariosContiguos()
    {
        SqlConnectionFactory factory = new(CargarConfigReal());
        CitaRepository repo = new(factory);
        
        DateTime fechaFutura = new(2030, 5, 15, 10, 0, 0);
        
        // 1. Agendar una cita inicial (requiere que Cliente 1, Paciente 1, etc. existan en la BD)
        int idCita = repo.Agendar(new Cita
        {
            IdCliente = 1,
            IdPaciente = 1,
            IdServicio = 1,
            IdTecnico = 1,
            FechaHora = fechaFutura
        }, duracionMinutos: 60);
        
        Assert.IsTrue(idCita > 0, "No se pudo agendar la cita de prueba en SQL Server.");

        // 2. Verificar que hay conflicto si intenta empezar a los 30 min (se traslapan)
        Assert.IsTrue(repo.HayConflictoAgenda(1, fechaFutura.AddMinutes(30), 60), 
            "Debería detectar conflicto porque se traslapan las horas.");

        // 3. Verificar que NO hay conflicto si empieza justo a los 60 min (horario contiguo)
        Assert.IsFalse(repo.HayConflictoAgenda(1, fechaFutura.AddMinutes(60), 60), 
            "No debería haber conflicto porque empieza justo cuando termina la anterior.");
    }
}