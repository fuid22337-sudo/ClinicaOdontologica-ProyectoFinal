namespace ProyectoFinal.Services;

public sealed class ConfiguracionAplicacion
{
    public string NombreClinica { get; set; } = "Clínica Odontológica";
    public decimal TasaImpuesto { get; set; }
    public string IdiomaPorDefecto { get; set; } = "es";
    public string CadenaConexion { get; set; } = "Server=localhost;Database=ClinicaOdontologica;Integrated Security=True;TrustServerCertificate=True;";
}
