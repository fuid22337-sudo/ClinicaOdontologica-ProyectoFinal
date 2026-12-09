using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using ProyectoFinal.Models;
using ProyectoFinal.Services;

namespace ProyectoFinal.Repositories;

/// <summary>
/// Administra la persistencia transaccional de citas y la validación de no-solapamiento de agenda en SQL Server.
/// </summary>
/// <param name="connectionFactory">Fábrica de conexiones SQL Server.</param>
public sealed class CitaRepository(SqlConnectionFactory connectionFactory)
{
    private const int DuracionPredeterminadaMinutos = 60;

    /// <summary>
    /// Recupera todas las citas registradas con sus relaciones y desglose financiero.
    /// </summary>
    /// <returns>Lista de citas ordenadas de la más reciente a la más antigua.</returns>
    public List<Cita> ObtenerTodas()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            SELECT c.Id, c.IdCliente, cl.Nombre, c.IdPaciente, p.Nombre, c.IdServicio, s.Nombre,
                   c.IdTecnico, t.Nombre, c.FechaHora, c.DuracionMinutos, c.Estatus,
                   c.TipoServicio, c.Diagnostico, c.CantidadInsumos, c.Subtotal, c.Impuesto, c.Total
            FROM dbo.Citas AS c
            INNER JOIN dbo.Clientes AS cl ON cl.Id = c.IdCliente
            INNER JOIN dbo.Pacientes AS p ON p.Id = c.IdPaciente
            INNER JOIN dbo.Servicios AS s ON s.Id = c.IdServicio
            INNER JOIN dbo.Tecnicos AS t ON t.Id = c.IdTecnico
            ORDER BY c.FechaHora DESC;
            """;
        using SqlCommand command = new(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Cita> citas = [];
        while (reader.Read())
        {
            citas.Add(new Cita
            {
                Id = reader.GetInt32(0),
                IdCliente = reader.GetInt32(1),
                Cliente = reader.GetString(2),
                IdPaciente = reader.GetInt32(3),
                Paciente = reader.GetString(4),
                IdServicio = reader.GetInt32(5),
                Servicio = reader.GetString(6),
                IdTecnico = reader.GetInt32(7),
                Tecnico = reader.GetString(8),
                FechaHora = reader.GetDateTime(9),
                DuracionMinutos = reader.GetInt32(10),
                Estatus = reader.GetString(11),
                TipoServicio = reader.GetString(12),
                Diagnostico = reader.GetString(13),
                CantidadInsumos = reader.GetInt32(14),
                Subtotal = reader.GetDecimal(15),
                Impuesto = reader.GetDecimal(16),
                Total = reader.GetDecimal(17)
            });
        }
        return citas;
    }

    /// <summary>
    /// Valida que el intervalo de la cita caiga dentro del horario operativo configurado en JSON.
    /// </summary>
    /// <param name="fechaHora">Fecha y hora de inicio propuesta.</param>
    /// <param name="duracionMinutos">Duración en minutos.</param>
    /// <param name="config">Configuración operativa vigente.</param>
    /// <returns><c>true</c> si el horario es válido; de lo contrario <c>false</c>.</returns>
    public static bool EstaDentroHorarioComercial(DateTime fechaHora, int duracionMinutos, ConfiguracionAplicacion config)
    {
        ArgumentNullException.ThrowIfNull(config);
        if (!TimeSpan.TryParseExact(config.HorarioApertura, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan apertura) ||
            !TimeSpan.TryParseExact(config.HorarioCierre, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan cierre))
        {
            return true;
        }

        TimeSpan inicio = fechaHora.TimeOfDay;
        TimeSpan fin = fechaHora.AddMinutes(duracionMinutos).TimeOfDay;
        return fechaHora.Date == fechaHora.AddMinutes(duracionMinutos).Date && inicio >= apertura && fin <= cierre;
    }

    /// <summary>
    /// Verifica si existe traslape de horario para un especialista en la fecha indicada.
    /// </summary>
    /// <param name="idTecnico">Identificador del especialista.</param>
    /// <param name="fechaHora">Inicio del intervalo propuesto.</param>
    /// <param name="duracionMinutos">Duración en minutos.</param>
    /// <param name="idCitaExcluir">Identificador opcional a ignorar durante una reprogramación.</param>
    /// <returns><c>true</c> si hay conflicto de agenda.</returns>
    public bool HayConflictoAgenda(int idTecnico, DateTime fechaHora, int duracionMinutos = DuracionPredeterminadaMinutos, int? idCitaExcluir = null)
    {
        if (idTecnico <= 0) throw new ArgumentOutOfRangeException(nameof(idTecnico));
        if (duracionMinutos <= 0) throw new ArgumentOutOfRangeException(nameof(duracionMinutos));

        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        return HayConflictoAgenda(connection, null, idTecnico, fechaHora, duracionMinutos, idCitaExcluir);
    }

    /// <summary>
    /// Registra una nueva cita en SQL Server dentro de una transacción serializable.
    /// </summary>
    /// <param name="cita">Entidad cita con sus datos y costos calculados.</param>
    /// <param name="duracionMinutos">Duración de la sesión en minutos.</param>
    /// <returns>Identificador generado en SQL Server.</returns>
    public int Agendar(Cita cita, int duracionMinutos = DuracionPredeterminadaMinutos)
    {
        ArgumentNullException.ThrowIfNull(cita);
        if (duracionMinutos <= 0) throw new ArgumentOutOfRangeException(nameof(duracionMinutos));

        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        if (HayConflictoAgenda(connection, transaction, cita.IdTecnico, cita.FechaHora, duracionMinutos, null))
        {
            transaction.Rollback();
            throw new InvalidOperationException("El especialista ya tiene una cita que se cruza con ese horario.");
        }

        const string sql = """
            INSERT INTO dbo.Citas (IdCliente, IdPaciente, IdServicio, IdTecnico, FechaHora, Estatus, DuracionMinutos,
                                   TipoServicio, Diagnostico, CantidadInsumos, Subtotal, Impuesto, Total)
            VALUES (@IdCliente, @IdPaciente, @IdServicio, @IdTecnico, @FechaHora, @Estatus, @DuracionMinutos,
                    @TipoServicio, @Diagnostico, @CantidadInsumos, @Subtotal, @Impuesto, @Total);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """;
        using SqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = cita.IdCliente;
        command.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = cita.IdPaciente;
        command.Parameters.Add("@IdServicio", SqlDbType.Int).Value = cita.IdServicio;
        command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = cita.IdTecnico;
        command.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = cita.FechaHora;
        command.Parameters.Add("@Estatus", SqlDbType.NVarChar, 20).Value = string.IsNullOrWhiteSpace(cita.Estatus) ? "Pendiente" : cita.Estatus;
        command.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value = duracionMinutos;
        command.Parameters.Add("@TipoServicio", SqlDbType.NVarChar, 20).Value = string.IsNullOrWhiteSpace(cita.TipoServicio) ? "Estandar" : cita.TipoServicio;
        command.Parameters.Add("@Diagnostico", SqlDbType.NVarChar, 500).Value = cita.Diagnostico ?? string.Empty;
        command.Parameters.Add("@CantidadInsumos", SqlDbType.Int).Value = Math.Max(1, cita.CantidadInsumos);
        command.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = cita.Subtotal;
        command.Parameters.Add("@Impuesto", SqlDbType.Decimal).Value = cita.Impuesto;
        command.Parameters.Add("@Total", SqlDbType.Decimal).Value = cita.Total;

        int id = (int)command.ExecuteScalar()!;
        transaction.Commit();
        return id;
    }

    /// <summary>
    /// Actualiza estatus, diagnóstico, especialista o horario de una cita existente validando no-solapamiento.
    /// </summary>
    /// <param name="cita">Cita con los valores modificados.</param>
    public void Actualizar(Cita cita)
    {
        ArgumentNullException.ThrowIfNull(cita);
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        if (cita.Estatus != "Cancelada" &&
            HayConflictoAgenda(connection, transaction, cita.IdTecnico, cita.FechaHora, cita.DuracionMinutos, cita.Id))
        {
            transaction.Rollback();
            throw new InvalidOperationException("El especialista ya tiene una cita que se cruza con ese horario.");
        }

        const string sql = """
            UPDATE dbo.Citas
            SET IdTecnico = @IdTecnico,
                FechaHora = @FechaHora,
                DuracionMinutos = @DuracionMinutos,
                Estatus = @Estatus,
                Diagnostico = @Diagnostico
            WHERE Id = @Id;
            """;
        using SqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = cita.Id;
        command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = cita.IdTecnico;
        command.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = cita.FechaHora;
        command.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value = cita.DuracionMinutos;
        command.Parameters.Add("@Estatus", SqlDbType.NVarChar, 20).Value = cita.Estatus;
        command.Parameters.Add("@Diagnostico", SqlDbType.NVarChar, 500).Value = cita.Diagnostico ?? string.Empty;
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    private static bool HayConflictoAgenda(SqlConnection connection, SqlTransaction? transaction,
        int idTecnico, DateTime fechaHora, int duracionMinutos, int? idCitaExcluir)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Citas WITH (UPDLOCK, HOLDLOCK)
            WHERE IdTecnico = @IdTecnico
              AND Estatus <> @Cancelada
              AND (@IdExcluir IS NULL OR Id <> @IdExcluir)
              AND FechaHora < @FinNueva
              AND DATEADD(minute, DuracionMinutos, FechaHora) > @InicioNuevo;
            """;
        using SqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = idTecnico;
        command.Parameters.Add("@Cancelada", SqlDbType.NVarChar, 20).Value = "Cancelada";
        command.Parameters.Add("@IdExcluir", SqlDbType.Int).Value = (object?)idCitaExcluir ?? DBNull.Value;
        command.Parameters.Add("@FinNueva", SqlDbType.DateTime2).Value = fechaHora.AddMinutes(duracionMinutos);
        command.Parameters.Add("@InicioNuevo", SqlDbType.DateTime2).Value = fechaHora;
        return (int)command.ExecuteScalar()! > 0;
    }
}