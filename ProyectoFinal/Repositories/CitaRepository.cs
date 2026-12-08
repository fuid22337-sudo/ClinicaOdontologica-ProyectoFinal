using Microsoft.Data.SqlClient;
using System.Data;
using ProyectoFinal.Models;

namespace ProyectoFinal.Repositories;

public sealed class CitaRepository(SqlConnectionFactory connectionFactory)
{
    private const int DuracionPredeterminadaMinutos = 60;

    public List<Cita> ObtenerTodas()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            SELECT c.Id, c.IdCliente, cl.Nombre, c.IdPaciente, p.Nombre, c.IdServicio, s.Nombre,
                   c.IdTecnico, t.Nombre, c.FechaHora, c.Estatus, s.PrecioBase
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
                Id = reader.GetInt32(0), IdCliente = reader.GetInt32(1), Cliente = reader.GetString(2),
                IdPaciente = reader.GetInt32(3), Paciente = reader.GetString(4), IdServicio = reader.GetInt32(5),
                Servicio = reader.GetString(6), IdTecnico = reader.GetInt32(7), Tecnico = reader.GetString(8),
                FechaHora = reader.GetDateTime(9), Estatus = reader.GetString(10), Precio = reader.GetDecimal(11)
            });
        }
        return citas;
    }

    public bool HayConflictoAgenda(int idTecnico, DateTime fechaHora, int duracionMinutos = DuracionPredeterminadaMinutos)
    {
        if (idTecnico <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(idTecnico));
        }
        if (duracionMinutos <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(duracionMinutos));
        }

        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        return HayConflictoAgenda(connection, null, idTecnico, fechaHora, duracionMinutos);
    }

    public int Agendar(Cita cita, int duracionMinutos = DuracionPredeterminadaMinutos)
    {
        ArgumentNullException.ThrowIfNull(cita);
        if (duracionMinutos <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(duracionMinutos));
        }

        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        if (HayConflictoAgenda(connection, transaction, cita.IdTecnico, cita.FechaHora, duracionMinutos))
        {
            transaction.Rollback();
            throw new InvalidOperationException("El técnico ya tiene una cita que se cruza con ese horario.");
        }

        const string sql = """
            INSERT INTO dbo.Citas (IdCliente, IdPaciente, IdServicio, IdTecnico, FechaHora, Estatus, DuracionMinutos)
            VALUES (@IdCliente, @IdPaciente, @IdServicio, @IdTecnico, @FechaHora, @Estatus, @DuracionMinutos);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """;
        using SqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = cita.IdCliente;
        command.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = cita.IdPaciente;
        command.Parameters.Add("@IdServicio", SqlDbType.Int).Value = cita.IdServicio;
        command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = cita.IdTecnico;
        command.Parameters.Add("@FechaHora", SqlDbType.DateTime2).Value = cita.FechaHora;
        command.Parameters.Add("@Estatus", SqlDbType.NVarChar, 20).Value = "Pendiente";
        command.Parameters.Add("@DuracionMinutos", SqlDbType.Int).Value = duracionMinutos;

        int id = (int)command.ExecuteScalar()!;
        transaction.Commit();
        return id;
    }

    private static bool HayConflictoAgenda(SqlConnection connection, SqlTransaction? transaction,
        int idTecnico, DateTime fechaHora, int duracionMinutos)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Citas WITH (UPDLOCK, HOLDLOCK)
            WHERE IdTecnico = @IdTecnico
              AND Estatus <> @Cancelada
              AND FechaHora < @FinNueva
              AND DATEADD(minute, DuracionMinutos, FechaHora) > @InicioNuevo;
            """;
        using SqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@IdTecnico", SqlDbType.Int).Value = idTecnico;
        command.Parameters.Add("@Cancelada", SqlDbType.NVarChar, 20).Value = "Cancelada";
        command.Parameters.Add("@FinNueva", SqlDbType.DateTime2).Value = fechaHora.AddMinutes(duracionMinutos);
        command.Parameters.Add("@InicioNuevo", SqlDbType.DateTime2).Value = fechaHora;
        return (int)command.ExecuteScalar()! > 0;
    }
}
