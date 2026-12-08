using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace ProyectoFinal.Repositories;

public sealed class ServicioRepository(SqlConnectionFactory connectionFactory)
{
    public (int Insertados, int Actualizados) ImportarCsv(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException("No se encontró el archivo CSV.", ruta);
        }

        string[] lineas = File.ReadAllLines(ruta);
        if (lineas.Length < 2)
        {
            throw new InvalidDataException("El CSV debe incluir encabezado y al menos un servicio.");
        }

        using SqlConnection connection = connectionFactory.Crear();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction();
        int insertados = 0;
        int actualizados = 0;
        using (SqlCommand identityCommand = new("SET IDENTITY_INSERT dbo.Servicios ON;", connection, transaction))
        {
            identityCommand.ExecuteNonQuery();
        }

        for (int indice = 1; indice < lineas.Length; indice++)
        {
            if (string.IsNullOrWhiteSpace(lineas[indice]))
            {
                continue;
            }

            try
            {
                List<string> campos = SepararCampos(lineas[indice]);
                if (campos.Count != 3 || !int.TryParse(campos[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0 ||
                    string.IsNullOrWhiteSpace(campos[1]) ||
                    !decimal.TryParse(campos[2].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal precio) || precio < 0)
                {
                    throw new FormatException("Se esperaba Id, Nombre y PrecioBase no negativos.");
                }

                using SqlCommand command = new("""
                    IF EXISTS (SELECT 1 FROM dbo.Servicios WHERE Id = @Id)
                    BEGIN
                        UPDATE dbo.Servicios SET PrecioBase = @PrecioBase WHERE Id = @Id;
                        SELECT CAST(0 AS int);
                    END
                    ELSE
                    BEGIN
                        INSERT INTO dbo.Servicios (Id, Nombre, PrecioBase) VALUES (@Id, @Nombre, @PrecioBase);
                        SELECT CAST(1 AS int);
                    END;
                    """, connection, transaction);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                command.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = campos[1].Trim();
                command.Parameters.Add("@PrecioBase", SqlDbType.Decimal).Value = precio;
                command.Parameters["@PrecioBase"].Precision = 12;
                command.Parameters["@PrecioBase"].Scale = 2;
                if ((int)command.ExecuteScalar()! == 1)
                {
                    insertados++;
                }
                else
                {
                    actualizados++;
                }
            }
            catch (Exception ex) when (ex is FormatException or SqlException)
            {
                throw new InvalidDataException($"Error en la línea {indice + 1} del CSV: {ex.Message}", ex);
            }
        }

        using (SqlCommand identityCommand = new("SET IDENTITY_INSERT dbo.Servicios OFF;", connection, transaction))
        {
            identityCommand.ExecuteNonQuery();
        }
        transaction.Commit();
        return (insertados, actualizados);
    }

    private static List<string> SepararCampos(string linea)
    {
        List<string> campos = [];
        System.Text.StringBuilder campo = new();
        bool entreComillas = false;
        for (int i = 0; i < linea.Length; i++)
        {
            char caracter = linea[i];
            if (caracter == '"')
            {
                if (entreComillas && i + 1 < linea.Length && linea[i + 1] == '"')
                {
                    campo.Append('"');
                    i++;
                }
                else
                {
                    entreComillas = !entreComillas;
                }
            }
            else if (caracter == ',' && !entreComillas)
            {
                campos.Add(campo.ToString());
                campo.Clear();
            }
            else
            {
                campo.Append(caracter);
            }
        }

        if (entreComillas)
        {
            throw new FormatException("Hay comillas sin cerrar.");
        }
        campos.Add(campo.ToString());
        return campos;
    }
}
