using System.Text.Encodings.Web;
using System.Text.Json;

namespace ProyectoFinal.Services;

/// <summary>
/// Administra la lectura y escritura de los parámetros operativos en appsettings.json.
/// </summary>
public static class ConfiguracionService
{
    private static readonly JsonSerializerOptions OpcionesJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// Carga y deserializa la configuración desde el archivo JSON especificado.
    /// </summary>
    /// <param name="ruta">Ruta física del archivo appsettings.json.</param>
    /// <returns>Instancia de <see cref="ConfiguracionAplicacion"/> con los parámetros cargados.</returns>
    public static ConfiguracionAplicacion Cargar(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException("No se encontró appsettings.json.", ruta);
        }

        string json = File.ReadAllText(ruta);
        return JsonSerializer.Deserialize<ConfiguracionAplicacion>(json, OpcionesJson)
            ?? throw new InvalidDataException("appsettings.json no contiene una configuración válida.");
    }

    /// <summary>
    /// Guarda los parámetros operativos actualizados en el archivo JSON especificado.
    /// </summary>
    /// <param name="ruta">Ruta física del archivo appsettings.json.</param>
    /// <param name="configuracion">Objeto con los parámetros a persistir.</param>
    public static void Guardar(string ruta, ConfiguracionAplicacion configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);
        string json = JsonSerializer.Serialize(configuracion, OpcionesJson);
        File.WriteAllText(ruta, json);
    }
}