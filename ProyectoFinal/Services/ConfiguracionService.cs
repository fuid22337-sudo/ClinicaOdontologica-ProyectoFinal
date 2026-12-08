using System.Text.Json;

namespace ProyectoFinal.Services;

public static class ConfiguracionService
{
    public static ConfiguracionAplicacion Cargar(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException("No se encontró appsettings.json.", ruta);
        }

        string json = File.ReadAllText(ruta);
        return JsonSerializer.Deserialize<ConfiguracionAplicacion>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("appsettings.json no contiene una configuración válida.");
    }
}
