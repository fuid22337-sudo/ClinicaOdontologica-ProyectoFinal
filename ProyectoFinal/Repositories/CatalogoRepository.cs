using Microsoft.Data.SqlClient;
using ProyectoFinal.Models;

namespace ProyectoFinal.Repositories;

public sealed class CatalogoRepository(SqlConnectionFactory connectionFactory)
{
    public List<Cliente> ObtenerClientes()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("SELECT Id, Nombre, Telefono FROM dbo.Clientes ORDER BY Nombre;", connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Cliente> clientes = [];
        while (reader.Read())
        {
            clientes.Add(new Cliente { Id = reader.GetInt32(0), Nombre = reader.GetString(1), Telefono = reader.GetString(2) });
        }
        return clientes;
    }

    public List<Paciente> ObtenerPacientes()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("SELECT Id, Nombre, IdCliente FROM dbo.Pacientes ORDER BY Nombre;", connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Paciente> pacientes = [];
        while (reader.Read())
        {
            pacientes.Add(new Paciente { Id = reader.GetInt32(0), Nombre = reader.GetString(1), IdCliente = reader.GetInt32(2) });
        }
        return pacientes;
    }

    public List<ServicioCatalogo> ObtenerServicios()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("SELECT Id, Nombre, PrecioBase FROM dbo.Servicios ORDER BY Nombre;", connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<ServicioCatalogo> servicios = [];
        while (reader.Read())
        {
            servicios.Add(new ServicioCatalogo { Id = reader.GetInt32(0), Nombre = reader.GetString(1), PrecioBase = reader.GetDecimal(2) });
        }
        return servicios;
    }

    public List<Tecnico> ObtenerTecnicos()
    {
        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlCommand command = new("SELECT Id, Nombre FROM dbo.Tecnicos ORDER BY Nombre;", connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Tecnico> tecnicos = [];
        while (reader.Read())
        {
            tecnicos.Add(new Tecnico { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
        }
        return tecnicos;
    }
}
