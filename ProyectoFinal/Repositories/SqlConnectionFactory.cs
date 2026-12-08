using Microsoft.Data.SqlClient;
using ProyectoFinal.Services;

namespace ProyectoFinal.Repositories;

public sealed class SqlConnectionFactory(ConfiguracionAplicacion configuracion)
{
    public SqlConnection Crear() => new(configuracion.CadenaConexion);
}
