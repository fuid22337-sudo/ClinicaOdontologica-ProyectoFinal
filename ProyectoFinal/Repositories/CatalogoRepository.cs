using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoFinal.Models;

namespace ProyectoFinal.Repositories;

/// <summary>
/// Gestiona las operaciones de persistencia en SQL Server para clientes, pacientes, servicios y especialistas.
/// </summary>
/// <param name="connectionFactory">Fábrica de conexiones SQL Server.</param>
public sealed class CatalogoRepository(SqlConnectionFactory connectionFactory)
{
    /// <summary>
    /// Obtiene la lista de clientes activos registrados, con filtro opcional por nombre o teléfono.
    /// </summary>
    /// <param name="filtro">Texto opcional para búsqueda parcial.</param>
    /// <returns>Lista ordenada de clientes activos.</returns>
    public List<Cliente> ObtenerClientes(string filtro = "")
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            SELECT Id, Nombre, Telefono, Correo, EsFrecuente, Activo
            FROM dbo.Clientes
            WHERE Activo = 1
              AND (@Filtro = N'' OR Nombre LIKE N'%' + @Filtro + N'%' OR Telefono LIKE N'%' + @Filtro + N'%')
            ORDER BY Nombre;
            """;
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Filtro", SqlDbType.NVarChar, 120).Value = filtro.Trim();
        using SqlDataReader reader = command.ExecuteReader();
        List<Cliente> clientes = [];
        while (reader.Read())
        {
            clientes.Add(new Cliente
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Telefono = reader.GetString(2),
                Correo = reader.GetString(3),
                EsFrecuente = reader.GetBoolean(4),
                Activo = reader.GetBoolean(5)
            });
        }
        return clientes;
    }

    /// <summary>
    /// Inserta un nuevo cliente en SQL Server y devuelve su identificador generado.
    /// </summary>
    /// <param name="cliente">Datos del cliente a registrar.</param>
    /// <returns>Identificador asignado en la base de datos.</returns>
    public int InsertarCliente(Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            INSERT INTO dbo.Clientes (Nombre, Telefono, Correo, EsFrecuente, Activo)
            VALUES (@Nombre, @Telefono, @Correo, @EsFrecuente, 1);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """;
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = cliente.Nombre.Trim();
        command.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30).Value = cliente.Telefono.Trim();
        command.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = cliente.Correo.Trim();
        command.Parameters.Add("@EsFrecuente", SqlDbType.Bit).Value = cliente.EsFrecuente;
        return (int)command.ExecuteScalar()!;
    }

    /// <summary>
    /// Actualiza los datos de un cliente existente en SQL Server.
    /// </summary>
    /// <param name="cliente">Entidad cliente con los valores modificados.</param>
    public void ActualizarCliente(Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            UPDATE dbo.Clientes
            SET Nombre = @Nombre,
                Telefono = @Telefono,
                Correo = @Correo,
                EsFrecuente = @EsFrecuente
            WHERE Id = @Id;
            """;
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = cliente.Id;
        command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = cliente.Nombre.Trim();
        command.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30).Value = cliente.Telefono.Trim();
        command.Parameters.Add("@Correo", SqlDbType.NVarChar, 120).Value = cliente.Correo.Trim();
        command.Parameters.Add("@EsFrecuente", SqlDbType.Bit).Value = cliente.EsFrecuente;
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Realiza la baja lógica de un cliente y sus pacientes asociados dentro de una transacción.
    /// </summary>
    /// <param name="idCliente">Identificador del cliente a desactivar.</param>
    public void EliminarClienteLogico(int idCliente)
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();
        try
        {
            using (SqlCommand cmdPacientes = new("UPDATE dbo.Pacientes SET Activo = 0 WHERE IdCliente = @IdCliente;", connection, transaction))
            {
                cmdPacientes.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
                cmdPacientes.ExecuteNonQuery();
            }

            using (SqlCommand cmdCliente = new("UPDATE dbo.Clientes SET Activo = 0 WHERE Id = @IdCliente;", connection, transaction))
            {
                cmdCliente.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
                cmdCliente.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Obtiene todos los pacientes activos registrados.
    /// </summary>
    /// <returns>Lista completa de pacientes activos.</returns>
    public List<Paciente> ObtenerPacientes()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            SELECT Id, Nombre, NotasClinicas, IdCliente, Activo
            FROM dbo.Pacientes
            WHERE Activo = 1
            ORDER BY Nombre;
            """;
        using SqlCommand command = new(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Paciente> pacientes = [];
        while (reader.Read())
        {
            pacientes.Add(new Paciente
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                NotasClinicas = reader.GetString(2),
                IdCliente = reader.GetInt32(3),
                Activo = reader.GetBoolean(4)
            });
        }
        return pacientes;
    }

    /// <summary>
    /// Inserta un nuevo paciente vinculado a un cliente titular.
    /// </summary>
    /// <param name="paciente">Datos del paciente a registrar.</param>
    /// <returns>Identificador generado en SQL Server.</returns>
    public int InsertarPaciente(Paciente paciente)
    {
        ArgumentNullException.ThrowIfNull(paciente);
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            INSERT INTO dbo.Pacientes (Nombre, NotasClinicas, IdCliente, Activo)
            VALUES (@Nombre, @NotasClinicas, @IdCliente, 1);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """;
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = paciente.Nombre.Trim();
        command.Parameters.Add("@NotasClinicas", SqlDbType.NVarChar, 250).Value =
            string.IsNullOrWhiteSpace(paciente.NotasClinicas) ? "Sin alergias registradas" : paciente.NotasClinicas.Trim();
        command.Parameters.Add("@IdCliente", SqlDbType.Int).Value = paciente.IdCliente;
        return (int)command.ExecuteScalar()!;
    }

    /// <summary>
    /// Actualiza los datos clínicos o el nombre de un paciente existente.
    /// </summary>
    /// <param name="paciente">Paciente con los datos actualizados.</param>
    public void ActualizarPaciente(Paciente paciente)
    {
        ArgumentNullException.ThrowIfNull(paciente);
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        const string sql = """
            UPDATE dbo.Pacientes
            SET Nombre = @Nombre,
                NotasClinicas = @NotasClinicas
            WHERE Id = @Id;
            """;
        using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = paciente.Id;
        command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = paciente.Nombre.Trim();
        command.Parameters.Add("@NotasClinicas", SqlDbType.NVarChar, 250).Value =
            string.IsNullOrWhiteSpace(paciente.NotasClinicas) ? "Sin alergias registradas" : paciente.NotasClinicas.Trim();
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Realiza la baja lógica de un paciente.
    /// </summary>
    /// <param name="idPaciente">Identificador del paciente a desactivar.</param>
    public void EliminarPacienteLogico(int idPaciente)
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("UPDATE dbo.Pacientes SET Activo = 0 WHERE Id = @Id;", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idPaciente;
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Obtiene el catálogo de servicios activos disponibles.
    /// </summary>
    /// <returns>Lista de servicios ordenada alfabéticamente.</returns>
    public List<ServicioCatalogo> ObtenerServicios()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("SELECT Id, Nombre, PrecioBase FROM dbo.Servicios WHERE Activo = 1 ORDER BY Nombre;", connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<ServicioCatalogo> servicios = [];
        while (reader.Read())
        {
            servicios.Add(new ServicioCatalogo { Id = reader.GetInt32(0), Nombre = reader.GetString(1), PrecioBase = reader.GetDecimal(2) });
        }
        return servicios;
    }

    /// <summary>
    /// Obtiene el catálogo de especialistas activos.
    /// </summary>
    /// <returns>Lista de especialistas ordenada alfabéticamente.</returns>
    public List<Tecnico> ObtenerTecnicos()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("SELECT Id, Nombre FROM dbo.Tecnicos WHERE Activo = 1 ORDER BY Nombre;", connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Tecnico> tecnicos = [];
        while (reader.Read())
        {
            tecnicos.Add(new Tecnico { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
        }
        return tecnicos;
    }
}