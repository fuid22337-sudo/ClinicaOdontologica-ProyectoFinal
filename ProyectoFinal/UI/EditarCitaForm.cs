using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

/// <summary>
/// Formulario modal para actualizar el estatus, diagnóstico o programación de una cita existente.
/// </summary>
public partial class EditarCitaForm : Form
{
    private readonly Cita _cita = null!;
    private readonly CitaRepository _citaRepository = null!;
    private readonly ConfiguracionAplicacion _config = null!;
    private readonly IdiomaService _idioma = null!;

    /// <summary>Constructor predeterminado para el diseñador visual.</summary>
    public EditarCitaForm() => InitializeComponent();

    /// <summary>
    /// Inicializa el formulario de edición con la cita seleccionada.
    /// </summary>
    public EditarCitaForm(Cita cita, CatalogoRepository catalogoRepository, CitaRepository citaRepository,
        ConfiguracionAplicacion config, IdiomaService idioma)
    {
        _cita = cita;
        _citaRepository = citaRepository;
        _config = config;
        _idioma = idioma;
        InitializeComponent();

        List<Tecnico> tecnicos = catalogoRepository.ObtenerTecnicos();
        cmbTecnico.DisplayMember = nameof(Tecnico.Nombre);
        cmbTecnico.ValueMember = nameof(Tecnico.Id);
        cmbTecnico.DataSource = tecnicos;
        cmbTecnico.SelectedValue = cita.IdTecnico;

        cmbEstatus.Items.AddRange(["Pendiente", "En Proceso", "Finalizada", "Cancelada"]);
        cmbEstatus.SelectedItem = cita.Estatus;
        dtpFechaHora.Value = cita.FechaHora;
        txtDiagnostico.Text = cita.Diagnostico;
        AplicarIdioma();
    }

    private void AplicarIdioma()
    {
        Text = _idioma.Obtener("EditAppointment");
        lblTecnico.Text = _idioma.Obtener("Technician");
        lblFechaHora.Text = _idioma.Obtener("DateTime");
        lblEstatus.Text = _idioma.Obtener("Status");
        lblDiagnostico.Text = _idioma.Obtener("Diagnosis");
        btnGuardar.Text = _idioma.Obtener("Save");
        btnCancelar.Text = _idioma.Obtener("Cancel");
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (cmbTecnico.SelectedItem is not Tecnico tecnico || cmbEstatus.SelectedItem is not string estatus)
        {
            return;
        }

        if (estatus != "Cancelada" &&
            !CitaRepository.EstaDentroHorarioComercial(dtpFechaHora.Value, _cita.DuracionMinutos, _config))
        {
            MessageBox.Show(string.Format(_idioma.Obtener("OutOfBusinessHours"), _config.HorarioApertura, _config.HorarioCierre),
                _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _cita.IdTecnico = tecnico.Id;
            _cita.FechaHora = dtpFechaHora.Value;
            _cita.Estatus = estatus;
            _cita.Diagnostico = txtDiagnostico.Text.Trim();
            _citaRepository.Actualizar(_cita);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}