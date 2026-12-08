using System.Globalization;
using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

public partial class MainForm : Form
{
    private readonly ConfiguracionAplicacion _configuracion = null!;
    private readonly CitaRepository _citaRepository = null!;
    private readonly CatalogoRepository _catalogoRepository = null!;
    private readonly ServicioRepository _servicioRepository = null!;
    private readonly IdiomaService _idioma = null!;
    private List<Cita> _citas = [];

    public MainForm()
    {
        InitializeComponent();
    }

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
        btnAgendar.Text = _idioma.Obtener("Schedule");
        btnImportarCsv.Text = _idioma.Obtener("ImportCsv");
        btnExportarCorte.Text = _idioma.Obtener("ExportCash");
        lblDetalleTitulo.Text = _idioma.Obtener("AppointmentDetails");
        AsignarEncabezados();
        ActualizarDetalle();
    }

    private void AsignarEncabezados()
    {
        string[] columnas = ["Id", "IdCliente", "Cliente", "IdPaciente", "Paciente", "IdServicio", "Servicio", "IdTecnico", "Tecnico", "FechaHora", "Estatus", "Precio"];
        foreach (string columna in columnas)
        {
            if (dgvCitas.Columns.Contains(columna))
            {
                dgvCitas.Columns[columna].Visible = !columna.StartsWith("Id", StringComparison.Ordinal);
                dgvCitas.Columns[columna].HeaderText = columna switch
                {
                    "Cliente" => _idioma.Obtener("Client"),
                    "Paciente" => _idioma.Obtener("Patient"),
                    "Servicio" => _idioma.Obtener("Service"),
                    "Tecnico" => _idioma.Obtener("Technician"),
                    "FechaHora" => _idioma.Obtener("DateTime"),
                    "Estatus" => _idioma.Obtener("Status"),
                    "Precio" => _idioma.Obtener("Price"),
                    _ => columna
                };
            }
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

    private void dgvCitas_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCitas.Rows.Count)
        {
            return;
        }

        if (dgvCitas.Rows[e.RowIndex].DataBoundItem is not Cita cita)
        {
            return;
        }

        Color color = cita.Estatus switch
        {
            "Cancelada" => Color.MistyRose,
            "Finalizada" => Color.Honeydew,
            _ => dgvCitas.DefaultCellStyle.BackColor
        };
        dgvCitas.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
        dgvCitas.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = cita.Estatus == "Cancelada" ? Color.IndianRed :
            cita.Estatus == "Finalizada" ? Color.SeaGreen : SystemColors.Highlight;
        dgvCitas.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = cita.Estatus is "Cancelada" or "Finalizada"
            ? Color.White
            : SystemColors.HighlightText;
    }

    private void dgvCitas_SelectionChanged(object? sender, EventArgs e) => ActualizarDetalle();

    private void ActualizarDetalle()
    {
        Cita? cita = dgvCitas.CurrentRow?.DataBoundItem as Cita;
        if (cita is null)
        {
            lblDetalle.Text = _idioma.Obtener("NoSelection");
            return;
        }

        lblDetalle.Text = $"{_idioma.Obtener("Client")}: {cita.Cliente}\n\n" +
            $"{_idioma.Obtener("Patient")}: {cita.Paciente}\n\n" +
            $"{_idioma.Obtener("Service")}: {cita.Servicio}\n\n" +
            $"{_idioma.Obtener("Technician")}: {cita.Tecnico}\n\n" +
            $"{_idioma.Obtener("DateTime")}: {cita.FechaHora.ToString("g", CultureInfo.CurrentCulture)}\n\n" +
            $"{_idioma.Obtener("Status")}: {cita.Estatus}\n\n" +
            $"{_idioma.Obtener("Price")}: {cita.Precio.ToString("C", CultureInfo.CurrentCulture)}";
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

    private void btnImportarCsv_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialogo = new() { Filter = "CSV (*.csv)|*.csv", Title = _idioma.Obtener("ImportCsv") };
        if (dialogo.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            (int insertados, int actualizados) = _servicioRepository.ImportarCsv(dialogo.FileName);
            MessageBox.Show(string.Format(CultureInfo.CurrentCulture, _idioma.Obtener("CsvImported"), insertados, actualizados),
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
        if (dialogo.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            List<Cita> finalizadas = _citaRepository.ObtenerTodas().Where(cita => cita.Estatus == "Finalizada").ToList();
            using StreamWriter writer = new(dialogo.FileName, false, new System.Text.UTF8Encoding(true));
            writer.WriteLine("Id,Cliente,Paciente,Servicio,FechaHora,Precio");
            foreach (Cita cita in finalizadas)
            {
                writer.WriteLine(string.Join(',', cita.Id, Csv(cita.Cliente), Csv(cita.Paciente), Csv(cita.Servicio),
                    Csv(cita.FechaHora.ToString("s", CultureInfo.InvariantCulture)), cita.Precio.ToString(CultureInfo.InvariantCulture)));
            }
            writer.WriteLine($"Total,,,,,{finalizadas.Sum(cita => cita.Precio).ToString(CultureInfo.InvariantCulture)}");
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
