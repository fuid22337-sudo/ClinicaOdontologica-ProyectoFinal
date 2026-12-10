using System.Text.Json;

namespace ProyectoFinal.Services;

/// <summary>
/// Gestiona la carga de diccionarios JSON y la traducción dinámica de la interfaz de usuario.
/// </summary>
public sealed class IdiomaService
{
    private readonly string _directorioIdiomas;
    private Dictionary<string, string> _textos = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Inicializa el servicio de idiomas y carga el idioma indicado por defecto.
    /// </summary>
    /// <param name="directorioIdiomas">Ruta de la carpeta que contiene los diccionarios JSON.</param>
    public IdiomaService(string directorioIdiomas) => _directorioIdiomas = directorioIdiomas;

    /// <summary>
    /// Carga en memoria el archivo JSON correspondiente al código de idioma solicitado.
    /// </summary>
    /// <param name="idioma">Código del idioma a activar ("es" o "en").</param>
    public void Cargar(string idioma)
    {
        string ruta = Path.Combine(_directorioIdiomas, $"{idioma}.json");
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException($"No se encontró el archivo de idioma '{idioma}'.", ruta);
        }

        _textos = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(ruta))
            ?? throw new InvalidDataException($"El archivo de idioma '{idioma}' no es válido.");
    }
    /// <summary>
    /// Devuelve el texto traducido asociado a una clave de interfaz.
    /// </summary>
    /// <param name="clave">Identificador de la cadena en el diccionario JSON.</param>
    /// <returns>Texto localizado o la misma clave si no existe traducción.</returns>
    public string Obtener(string clave) => _textos.TryGetValue(clave, out string? valor) ? valor : clave;
}
