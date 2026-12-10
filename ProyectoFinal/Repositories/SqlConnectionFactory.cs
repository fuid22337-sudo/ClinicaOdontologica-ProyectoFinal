using Microsoft.Data.SqlClient;
using ProyectoFinal.Services;

namespace ProyectoFinal.Repositories;

/// <summary>
/// Crea instancias configuradas de conexión hacia Microsoft SQL Server.
/// </summary>
/// <param name="configuracion">Configuración operativa que contiene la cadena de conexión.</param>
public sealed class SqlConnectionFactory(ConfiguracionAplicacion configuracion)
{
    /// <summary>
    /// Inicializa y devuelve una nueva conexión SQL Server lista para abrirse.
    /// </summary>
    /// <returns>Instancia de <see cref="SqlConnection"/> configurada.</returns>
    public SqlConnection Crear() => new(configuracion.CadenaConexion);
}