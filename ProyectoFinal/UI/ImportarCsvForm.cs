using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

/// <summary>
/// Ventana de previsualización y auditoría de archivos CSV antes de sincronizar con SQL Server.
/// </summary>
public partial class ImportarCsvForm : Form
{
    private readonly ResultadoAuditoriaCsv _resultado = null!;
    private readonly ServicioRepository _servicioRepository = null!;
    private readonly IdiomaService _idioma = null!;

    /// <summary>Constructor predeterminado para el diseñador visual.</summary>
    public ImportarCsvForm() => InitializeComponent();

    /// <summary>Total de registros insertados tras confirmar.</summary>
    public int Insertados { get; private set; }

    /// <summary>Total de registros actualizados tras confirmar.</summary>
    public int Actualizados { get; private set; }

    /// <summary>Total de líneas con errores omitidas.</summary>
    public int ErroresOmitidos => _resultado.BitacoraErrores.Count;

    /// <summary>Inicializa la vista previa con el resultado de la auditoría CSV.</summary>
    public ImportarCsvForm(ResultadoAuditoriaCsv resultado, ServicioRepository servicioRepository, IdiomaService idioma)
    {
        _resultado = resultado;
        _servicioRepository = servicioRepository;
        _idioma = idioma;
        InitializeComponent();

        Text = _idioma.Obtener("ImportCsv");
        btnConfirmar.Text = _idioma.Obtener("Save");
        btnCancelar.Text = _idioma.Obtener("Cancel");

        dgvVistaPrevia.DataSource = _resultado.RegistrosValidos;
        txtBitacora.Text = _resultado.BitacoraErrores.Count == 0
            ? "Sin errores detectados en el archivo CSV."
            : string.Join(Environment.NewLine, _resultado.BitacoraErrores);

        btnConfirmar.Enabled = _resultado.RegistrosValidos.Count > 0;
    }

    private void btnConfirmar_Click(object? sender, EventArgs e)
    {
        try
        {
            (Insertados, Actualizados) = _servicioRepository.SincronizarCatalogo(_resultado.RegistrosValidos);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}