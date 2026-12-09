using System.Globalization;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

/// <summary>
/// Formulario administrativo para consultar y persistir parámetros operativos en appsettings.json.
/// </summary>
public partial class ConfiguracionForm : Form
{
    private readonly ConfiguracionAplicacion _configuracion = null!;
    private readonly IdiomaService _idioma = null!;
    private readonly string _rutaArchivo = string.Empty;

    /// <summary>Constructor predeterminado para el diseñador visual.</summary>
    public ConfiguracionForm() => InitializeComponent();

    /// <summary>
    /// Inicializa el formulario de configuración con los parámetros vigentes de la clínica.
    /// </summary>
    /// <param name="configuracion">Instancia activa de configuración en memoria.</param>
    /// <param name="idioma">Servicio de traducción dinámica.</param>
    /// <param name="rutaArchivo">Ruta física de appsettings.json.</param>
    public ConfiguracionForm(ConfiguracionAplicacion configuracion, IdiomaService idioma, string rutaArchivo)
    {
        _configuracion = configuracion;
        _idioma = idioma;
        _rutaArchivo = rutaArchivo;
        InitializeComponent();
        CargarValores();
        AplicarIdioma();
    }

    private void CargarValores()
    {
        txtNombreClinica.Text = _configuracion.NombreClinica;
        nudTasaImpuesto.Value = Math.Clamp(_configuracion.TasaImpuesto, 0m, 1m);
        txtMoneda.Text = _configuracion.Moneda;
        txtApertura.Text = _configuracion.HorarioApertura;
        txtCierre.Text = _configuracion.HorarioCierre;
        cmbIdiomaDefecto.SelectedIndex = string.Equals(_configuracion.IdiomaPorDefecto, "en", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    }

    private void AplicarIdioma()
    {
        Text = _idioma.Obtener("Settings");
        lblNombreClinica.Text = _idioma.Obtener("BusinessName");
        lblTasaImpuesto.Text = _idioma.Obtener("TaxRate");
        lblMoneda.Text = _idioma.Obtener("Currency");
        lblApertura.Text = _idioma.Obtener("OpeningTime");
        lblCierre.Text = _idioma.Obtener("ClosingTime");
        lblIdiomaDefecto.Text = _idioma.Obtener("DefaultLanguage");
        btnGuardar.Text = _idioma.Obtener("Save");
        btnCancelar.Text = _idioma.Obtener("Cancel");
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombreClinica.Text) || string.IsNullOrWhiteSpace(txtMoneda.Text) ||
            !TimeSpan.TryParseExact(txtApertura.Text.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan apertura) ||
            !TimeSpan.TryParseExact(txtCierre.Text.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan cierre) ||
            cierre <= apertura)
        {
            MessageBox.Show(_idioma.Obtener("InvalidAppointment"), _idioma.Obtener("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _configuracion.NombreClinica = txtNombreClinica.Text.Trim();
            _configuracion.TasaImpuesto = nudTasaImpuesto.Value;
            _configuracion.Moneda = txtMoneda.Text.Trim().ToUpperInvariant();
            _configuracion.HorarioApertura = apertura.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            _configuracion.HorarioCierre = cierre.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            _configuracion.IdiomaPorDefecto = cmbIdiomaDefecto.SelectedIndex == 1 ? "en" : "es";

            ConfiguracionService.Guardar(_rutaArchivo, _configuracion);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}