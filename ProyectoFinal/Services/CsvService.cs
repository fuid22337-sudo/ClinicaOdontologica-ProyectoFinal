using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ProyectoFinal.Models;

namespace ProyectoFinal.Services;

/// <summary>
/// Resultado de auditar y sanitizar un archivo CSV de catálogo antes de su persistencia.
/// </summary>
/// <param name="registrosValidos">Lista deduplicada de servicios listos para sincronizar.</param>
/// <param name="bitacoraErrores">Lista de advertencias o filas corruptas detectadas por número de línea.</param>
public sealed record ResultadoAuditoriaCsv(
    List<ServicioCatalogo> RegistrosValidos,
    List<string> BitacoraErrores);

/// <summary>
/// Proporciona servicios de auditoría, sanitización, importación y exportación en formato CSV.
/// </summary>
public static partial class CsvService
{

    [GeneratedRegex(@"[^a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s\-\.\,\(\)/]")]
    private static partial Regex CaracteresInvalidosRegex();

    /// <summary>
    /// Audita un archivo CSV línea por línea sin detenerse ante filas corruptas, sanitiza textos
    /// y deduplica códigos en memoria conservando la última ocurrencia válida.
    /// </summary>
    public static ResultadoAuditoriaCsv AuditarCatalogoServicios(string rutaArchivo)
    {
        if (!File.Exists(rutaArchivo))
        {
            throw new FileNotFoundException("No se encontró el archivo CSV.", rutaArchivo);
        }

        string[] lineas = File.ReadAllLines(rutaArchivo, Encoding.UTF8);
        if (lineas.Length < 2)
        {
            throw new InvalidDataException("El CSV debe incluir encabezado y al menos una fila de datos.");
        }

        // Usamos un diccionario para deduplicar por Id (conserva la última ocurrencia)
        Dictionary<int, ServicioCatalogo> deduplicados = [];
        List<string> errores = [];

        for (int i = 1; i < lineas.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lineas[i])) continue;

            try
            {
                List<string> campos = SepararCampos(lineas[i]);
                if (campos.Count < 3)
                {
                    errores.Add($"Línea {i + 1}: Se esperaban al menos 3 columnas (Id, Nombre, PrecioBase) y se encontraron {campos.Count}.");
                    continue;
                }

                if (!int.TryParse(campos[0].Trim(), out int id) || id <= 0)
                {
                    errores.Add($"Línea {i + 1}: El Id '{campos[0]}' no es un número entero válido.");
                    continue;
                }

                string nombreOriginal = campos[1].Trim();
                if (string.IsNullOrWhiteSpace(nombreOriginal))
                {
                    errores.Add($"Línea {i + 1}: El nombre del servicio está vacío.");
                    continue;
                }

                string nombreSanitizado = CaracteresInvalidosRegex().Replace(nombreOriginal, "").Trim();

                // Se intenta parsear usando cultura invariante (punto como separador decimal)
                if (!decimal.TryParse(campos[2].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal precio) || precio < 0)
                {
                    errores.Add($"Línea {i + 1}: El PrecioBase '{campos[2]}' no es un monto válido o es negativo.");
                    continue;
                }

                // Si el ID ya existe en el diccionario, se sobreescribe (última ocurrencia válida)
                deduplicados[id] = new ServicioCatalogo
                {
                    Id = id,
                    Nombre = nombreSanitizado,
                    PrecioBase = precio
                };
            }
            catch (Exception ex)
            {
                errores.Add($"Línea {i + 1}: Error inesperado al procesar la fila. Detalle: {ex.Message}");
            }
        }

        return new ResultadoAuditoriaCsv(deduplicados.Values.ToList(), errores);
    }

    /// <summary>
    /// Exporta el corte de caja de las citas finalizadas a un archivo CSV.
    /// </summary>
    public static void ExportarCorteCaja(string rutaArchivo, List<Cita> citas)
    {
        StringBuilder sb = new();
        sb.AppendLine("IdCita,Cliente,Paciente,Servicio,FechaHora,Subtotal,Impuesto,Total");

        foreach (Cita cita in citas)
        {
            // Se asume que Cita tiene propiedades para los nombres o que se pueden sacar de otra forma
            // Si tu modelo Cita solo tiene los Ids, tendrías que hacer un JOIN o lookup aquí.
            string cliente = cita.IdCliente.ToString();
            string paciente = cita.IdPaciente.ToString();
            string servicio = cita.IdServicio.ToString();

            sb.AppendLine($"{cita.Id},{cliente},{paciente},{servicio},{cita.FechaHora:yyyy-MM-dd HH:mm},{cita.Subtotal},{cita.Impuesto},{cita.Total}");
        }

        File.WriteAllText(rutaArchivo, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Separa una línea CSV respetando las comas dentro de comillas dobles.
    /// </summary>
    private static List<string> SepararCampos(string linea)
    {
        List<string> campos = [];
        bool enComillas = false;
        StringBuilder campoActual = new();

        for (int i = 0; i < linea.Length; i++)
        {
            char c = linea[i];

            if (c == '"')
            {
                enComillas = !enComillas;
            }
            else if (c == ',' && !enComillas)
            {
                campos.Add(campoActual.ToString());
                campoActual.Clear();
            }
            else
            {
                campoActual.Append(c);
            }
        }

        campos.Add(campoActual.ToString());
        return campos;
    }
}
