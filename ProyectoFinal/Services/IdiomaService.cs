using System.Text.Json;

namespace ProyectoFinal.Services;

public sealed class IdiomaService
{
    private readonly string _directorioIdiomas;
    private Dictionary<string, string> _textos = new(StringComparer.OrdinalIgnoreCase);

    public IdiomaService(string directorioIdiomas) => _directorioIdiomas = directorioIdiomas;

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

    public string Obtener(string clave) => _textos.TryGetValue(clave, out string? valor) ? valor : clave;
}
