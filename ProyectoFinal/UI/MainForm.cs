using System.Globalization;
using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

/// <summary>
/// Ventana principal del sistema con tablero de auditoría de citas, acceso a módulos y cambio de idioma en caliente.
/// </summary>
public partial class MainForm : Form
{
    private readonly ConfiguracionAplicacion _configuracion = null!;
    private readonly CitaRepository _citaRepository = null!;
    private readonly CatalogoRepository _catalogoRepository = null!;
    private readonly ServicioRepository _servicioRepository = null!;
    private readonly IdiomaService _idioma = null!;
    private List<Cita> _citas = [];

    /// <summary>Constructor predeterminado para el diseñador visual.</summary>
    public MainForm() => InitializeComponent();

    /// <summary>
    /// Inicializa la ventana principal inyectando los servicios y repositorios del sistema.
    /// </summary>
    public MainForm(ConfiguracionAplicacion configuracion, CitaRepository citaRepository,
        CatalogoRepository catalogoRepository, ServicioRepository servicioRepository, IdiomaService idioma)
    {
        _configuracion = configuracion;
        _citaRepository = citaRepository;
        _catalogoRepository = catalogoRepository;
        _servicioRepository = servicioRepository;
        _idioma = idioma;
        InitializeComponent();
        cmbIdioma.SelectedIndex = string.Equals(configuracion.IdiomaPorDefecto, "en", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        try
        {
            RecargarCitas();
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private void cmbIdioma_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string codigo = cmbIdioma.SelectedIndex == 1 ? "en" : "es";
        try
        {
            _idioma.Cargar(codigo);
            AplicarIdioma();
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private void AplicarIdioma()
    {
        Text = $"{_configuracion.NombreClinica} - {_idioma.Obtener("Appointments")}";
        lblIdioma.Text = _idioma.Obtener("Language");
        btnClientes.Text = _idioma.Obtener("Clients");
        btnAgendar.Text = _idioma.Obtener("Schedule");
        btnEditarCita.Text = _idioma.Obtener("EditAppointment");
        btnImportarCsv.Text = _idioma.Obtener("ImportCsv");
        btnExportarCorte.Text = _idioma.Obtener("ExportCash");
        btnConfiguracion.Text = _idioma.Obtener("Settings");
        lblDetalleTitulo.Text = _idioma.Obtener("AppointmentDetails");
        AsignarEncabezados();
        ActualizarDetalle();
    }

    private void AsignarEncabezados()
    {
        string[] visibles = ["Cliente", "Paciente", "Servicio", "Tecnico", "FechaHora", "Estatus", "Total"];
        foreach (DataGridViewColumn col in dgvCitas.Columns)
        {
            col.Visible = visibles.Contains(col.Name);
            col.HeaderText = col.Name switch
            {
                "Cliente" => _idioma.Obtener("Client"),
                "Paciente" => _idioma.Obtener("Patient"),
                "Servicio" => _idioma.Obtener("Service"),
                "Tecnico" => _idioma.Obtener("Technician"),
                "FechaHora" => _idioma.Obtener("DateTime"),
                "Estatus" => _idioma.Obtener("Status"),
                "Total" => _idioma.Obtener("Total"),
                _ => col.Name
            };
        }
    }

    private void RecargarCitas()
    {
        _citas = _citaRepository.ObtenerTodas();
        dgvCitas.DataSource = null;
        dgvCitas.DataSource = _citas;
        AsignarEncabezados();
        ActualizarDetalle();
    }

    private string TraducirEstatus(string estatus) => estatus switch
    {
        "Pendiente" => _idioma.Obtener("StatusPending"),
        "En Proceso" => _idioma.Obtener("StatusInProgress"),
        "Finalizada" => _idioma.Obtener("StatusCompleted"),
        "Cancelada" => _idioma.Obtener("StatusCancelled"),
        _ => estatus
    };

    private void dgvCitas_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCitas.Rows.Count) return;
        if (dgvCitas.Rows[e.RowIndex].DataBoundItem is not Cita cita) return;

        if (dgvCitas.Columns[e.ColumnIndex].Name == "Estatus" && e.Value is string rawEstatus)
        {
            e.Value = TraducirEstatus(rawEstatus);
            e.FormattingApplied = true;
        }

        Color color = cita.Estatus switch
        {
            "Cancelada" => Color.MistyRose,
            "Finalizada" => Color.Honeydew,
            "En Proceso" => Color.LemonChiffon,
            _ => dgvCitas.DefaultCellStyle.BackColor
        };
        dgvCitas.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
        dgvCitas.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = cita.Estatus switch
        {
            "Cancelada" => Color.IndianRed,
            "Finalizada" => Color.SeaGreen,
            "En Proceso" => Color.DarkGoldenrod,
            _ => SystemColors.Highlight
        };
        dgvCitas.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = cita.Estatus is "Cancelada" or "Finalizada" or "En Proceso"
            ? Color.White
            : SystemColors.HighlightText;
    }

    private void dgvCitas_SelectionChanged(object? sender, EventArgs e) => ActualizarDetalle();

    private void ActualizarDetalle()
    {
        if (dgvCitas.CurrentRow?.DataBoundItem is not Cita cita)
        {
            lblDetalle.Text = _idioma.Obtener("NoSelection");
            return;
        }

        lblDetalle.Text = $"{_idioma.Obtener("Client")}: {cita.Cliente}\n\n" +
            $"{_idioma.Obtener("Patient")}: {cita.Paciente}\n\n" +
            $"{_idioma.Obtener("Service")}: {cita.Servicio} ({cita.TipoServicio})\n\n" +
            $"{_idioma.Obtener("Technician")}: {cita.Tecnico}\n\n" +
            $"{_idioma.Obtener("DateTime")}: {cita.FechaHora:g}\n\n" +
            $"{_idioma.Obtener("Status")}: {TraducirEstatus(cita.Estatus)}\n\n" +
            $"{_idioma.Obtener("Diagnosis")}: {cita.Diagnostico}\n\n" +
            $"{_idioma.Obtener("Subtotal")}: {cita.Subtotal:C} {_configuracion.Moneda}\n" +
            $"{_idioma.Obtener("Tax")}: {cita.Impuesto:C} {_configuracion.Moneda}\n" +
            $"{_idioma.Obtener("Total")}: {cita.Total:C} {_configuracion.Moneda}";
    }

    private void btnClientes_Click(object? sender, EventArgs e)
    {
        using ClientesForm formulario = new(_catalogoRepository, _idioma);
        formulario.ShowDialog(this);
        RecargarCitas();
    }

    private void btnAgendar_Click(object? sender, EventArgs e)
    {
        try
        {
            using AppointmentForm formulario = new(_catalogoRepository, _citaRepository, _idioma);
            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                RecargarCitas();
                MessageBox.Show(_idioma.Obtener("AppointmentSaved"), _idioma.Obtener("Confirmed"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private void btnEditarCita_Click(object? sender, EventArgs e)
    {
        if (dgvCitas.CurrentRow?.DataBoundItem is not Cita cita) return;
        using EditarCitaForm formulario = new(cita, _catalogoRepository, _citaRepository, _configuracion, _idioma);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            RecargarCitas();
            MessageBox.Show(_idioma.Obtener("AppointmentSaved"), _idioma.Obtener("Confirmed"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void btnConfiguracion_Click(object? sender, EventArgs e)
    {
        string rutaConfig = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using ConfiguracionForm formulario = new(_configuracion, _idioma, rutaConfig);
        if (formulario.ShowDialog(this) == DialogResult.OK)
        {
            AplicarIdioma();
        }
    }

    private void btnImportarCsv_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialogo = new() { Filter = "CSV (*.csv)|*.csv", Title = _idioma.Obtener("ImportCsv") };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            (int insertados, int actualizados) = _servicioRepository.ImportarCsv(dialogo.FileName);
            MessageBox.Show(string.Format(CultureInfo.CurrentCulture, _idioma.Obtener("CsvImported"), insertados, actualizados, 0),
                _idioma.Obtener("Confirmed"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private void btnExportarCorte_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog dialogo = new()
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"corte-caja-{DateTime.Today:yyyyMMdd}.csv",
            Title = _idioma.Obtener("CashCut")
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            List<Cita> finalizadas = _citaRepository.ObtenerTodas()
                .Where(c => c.Estatus == "Finalizada" && c.FechaHora.Date == DateTime.Today)
                .ToList();
            using StreamWriter writer = new(dialogo.FileName, false, new System.Text.UTF8Encoding(true));
            writer.WriteLine("Id,Cliente,Paciente,Servicio,FechaHora,Subtotal,Impuesto,Total");
            foreach (Cita cita in finalizadas)
            {
                writer.WriteLine(string.Join(',', cita.Id, Csv(cita.Cliente), Csv(cita.Paciente), Csv(cita.Servicio),
                    Csv(cita.FechaHora.ToString("s", CultureInfo.InvariantCulture)),
                    cita.Subtotal.ToString(CultureInfo.InvariantCulture),
                    cita.Impuesto.ToString(CultureInfo.InvariantCulture),
                    cita.Total.ToString(CultureInfo.InvariantCulture)));
            }
            writer.WriteLine($"Total,,,,,,,{finalizadas.Sum(c => c.Total).ToString(CultureInfo.InvariantCulture)}");
            MessageBox.Show(_idioma.Obtener("ExportCompleted"), _idioma.Obtener("Confirmed"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private static string Csv(string valor) => $"\"{valor.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";

    private void MostrarError(Exception exception) =>
        MessageBox.Show(exception.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
}
