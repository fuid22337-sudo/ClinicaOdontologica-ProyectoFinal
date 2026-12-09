using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoFinal.Models;

namespace ProyectoFinal.Repositories;

/// <summary>
/// Persiste en SQL Server el catálogo de servicios previamente auditado mediante una transacción.
/// </summary>
/// <param name="connectionFactory">Fábrica de conexiones SQL Server.</param>
public sealed class ServicioRepository(SqlConnectionFactory connectionFactory)
{
    /// <summary>Inserta servicios nuevos o actualiza el precio base de los existentes dentro de una transacción.</summary>
    public (int Insertados, int Actualizados) SincronizarCatalogo(IEnumerable<ServicioCatalogo> servicios)
    {
        List<ServicioCatalogo> lista = servicios.ToList();
        if (lista.Count == 0) return (0, 0);

        using SqlConnection connection = connectionFactory.Create();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();

        int insertados = 0;
        int actualizados = 0;

        try
        {
            using (SqlCommand identityOn = new("SET IDENTITY_INSERT dbo.Servicios ON;", connection, transaction))
            {
                identityOn.ExecuteNonQuery();
            }

            // El SELECT devuelve 1 si fue INSERT y 0 si fue UPDATE
            const string sql = """
                IF EXISTS (SELECT 1 FROM dbo.Servicios WHERE Id = @Id)
                BEGIN
                    UPDATE dbo.Servicios SET Nombre = @Nombre, PrecioBase = @PrecioBase, Activo = 1 WHERE Id = @Id;
                    SELECT CAST(0 AS int);
                END
                ELSE
                BEGIN
                    INSERT INTO dbo.Servicios (Id, Nombre, PrecioBase, Activo) VALUES (@Id, @Nombre, @PrecioBase, 1);
                    SELECT CAST(1 AS int);
                END;
                """;

            foreach (ServicioCatalogo item in lista)
            {
                using SqlCommand command = new(sql, connection, transaction);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = item.Id;
                command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = item.Nombre;
                // Especificamos precisión y escala para evitar problemas con el tipo decimal
                SqlParameter paramPrecio = command.Parameters.Add("@PrecioBase", SqlDbType.Decimal);
                paramPrecio.Precision = 18;
                paramPrecio.Scale = 2;
                paramPrecio.Value = item.PrecioBase;

                // CORREGIDO: Si devuelve 1 es porque insertó. Si devuelve 0, actualizó.
                int resultado = (int)command.ExecuteScalar();
                if (resultado == 1)
                    insertados++;
                else
                    actualizados++;
            }

            using (SqlCommand identityOff = new("SET IDENTITY_INSERT dbo.Servicios OFF;", connection, transaction))
            {
                identityOff.ExecuteNonQuery();
            }

            transaction.Commit();
            return (insertados, actualizados);
        }
        catch (Exception)
        {
            transaction.Rollback();
            throw;
        }
    }
}