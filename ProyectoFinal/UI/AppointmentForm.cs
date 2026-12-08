using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

public partial class AppointmentForm : Form
{
    private readonly CitaRepository _citaRepository = null!;
    private readonly IdiomaService _idioma = null!;
    private readonly List<Cliente> _clientes = [];
    private readonly List<Paciente> _pacientes = [];
    private readonly List<ServicioCatalogo> _servicios = [];
    private readonly List<Tecnico> _tecnicos = [];

    public AppointmentForm()
    {
        InitializeComponent();
    }

    public AppointmentForm(CatalogoRepository catalogoRepository, CitaRepository citaRepository, IdiomaService idioma)
    {
        _citaRepository = citaRepository;
        _idioma = idioma;
        InitializeComponent();
        _clientes = catalogoRepository.ObtenerClientes();
        _pacientes = catalogoRepository.ObtenerPacientes();
        _servicios = catalogoRepository.ObtenerServicios();
        _tecnicos = catalogoRepository.ObtenerTecnicos();

        cmbCliente.DisplayMember = nameof(Cliente.Nombre);
        cmbCliente.DataSource = _clientes;
        cmbPaciente.DisplayMember = nameof(Paciente.Nombre);
        cmbServicio.DisplayMember = nameof(ServicioCatalogo.Nombre);
        cmbServicio.DataSource = _servicios;
        cmbTecnico.DisplayMember = nameof(Tecnico.Nombre);
        cmbTecnico.DataSource = _tecnicos;
        cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
        cmbCliente_SelectedIndexChanged(this, EventArgs.Empty);
        AplicarIdioma();

        if (_clientes.Count == 0 || _pacientes.Count == 0 || _servicios.Count == 0 || _tecnicos.Count == 0)
        {
            throw new InvalidOperationException(_idioma.Obtener("NoCatalogData"));
        }
    }

    private void AplicarIdioma()
    {
        Text = _idioma.Obtener("Schedule");
        lblCliente.Text = _idioma.Obtener("Client");
        lblPaciente.Text = _idioma.Obtener("Patient");
        lblServicio.Text = _idioma.Obtener("Service");
        lblTecnico.Text = _idioma.Obtener("Technician");
        lblFechaHora.Text = _idioma.Obtener("DateTime");
        btnGuardar.Text = _idioma.Obtener("Save");
        btnCancelar.Text = _idioma.Obtener("Cancel");
    }

    private void cmbCliente_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbCliente.SelectedItem is not Cliente cliente)
        {
            cmbPaciente.DataSource = null;
            return;
        }

        cmbPaciente.DataSource = _pacientes.Where(paciente => paciente.IdCliente == cliente.Id).ToList();
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (cmbCliente.SelectedItem is not Cliente cliente || cmbPaciente.SelectedItem is not Paciente paciente ||
            cmbServicio.SelectedItem is not ServicioCatalogo servicio || cmbTecnico.SelectedItem is not Tecnico tecnico)
        {
            MessageBox.Show(_idioma.Obtener("InvalidAppointment"), _idioma.Obtener("Error"),
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _citaRepository.Agendar(new Cita
            {
                IdCliente = cliente.Id,
                IdPaciente = paciente.Id,
                IdServicio = servicio.Id,
                IdTecnico = tecnico.Id,
                FechaHora = dtpFechaHora.Value,
                Estatus = "Pendiente"
            });
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
