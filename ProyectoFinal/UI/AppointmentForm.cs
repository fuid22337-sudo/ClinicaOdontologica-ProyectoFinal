using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

/// <summary>
/// Formulario modal para agendar nuevas citas aplicando cálculo polimórfico y validación de horario.
/// </summary>
public partial class AppointmentForm : Form
{
    private readonly CitaRepository _citaRepository = null!;
    private readonly ConfiguracionAplicacion _config = null!;
    private readonly IdiomaService _idioma = null!;
    private readonly List<Cliente> _clientes = [];
    private readonly List<Paciente> _pacientes = [];
    private readonly List<ServicioCatalogo> _servicios = [];
    private readonly List<Tecnico> _tecnicos = [];

    /// <summary>
    /// Constructor predeterminado para el diseñador visual.
    /// </summary>
    public AppointmentForm() => InitializeComponent();

    /// <summary>
    /// Inicializa el formulario de agenda con los catálogos activos y configuración vigente.
    /// </summary>
    public AppointmentForm(CatalogoRepository catalogoRepository, CitaRepository citaRepository, ConfiguracionAplicacion config, IdiomaService idioma)
    {
        _citaRepository = citaRepository;
        _config = config;
        _idioma = idioma;
        InitializeComponent();

        _clientes = catalogoRepository.ObtenerClientes();
        _pacientes = catalogoRepository.ObtenerPacientes();
        _servicios = catalogoRepository.ObtenerServicios();
        _tecnicos = catalogoRepository.ObtenerTecnicos();

        if (_clientes.Count == 0 || _pacientes.Count == 0 || _servicios.Count == 0 || _tecnicos.Count == 0)
        {
            throw new InvalidOperationException(_idioma.Obtener("NoCatalogData"));
        }

        cmbCliente.DisplayMember = nameof(Cliente.Nombre);
        cmbCliente.DataSource = _clientes;

        cmbPaciente.DisplayMember = nameof(Paciente.Nombre);
        cmbPaciente.DataSource = _pacientes;

        cmbServicio.DisplayMember = nameof(ServicioCatalogo.Nombre);
        cmbServicio.DataSource = _servicios;

        cmbTecnico.DisplayMember = nameof(Tecnico.Nombre);
        cmbTecnico.DataSource = _tecnicos;

        cmbTipoServicio.Items.AddRange([_idioma.Obtener("Standard"), _idioma.Obtener("Urgent"), _idioma.Obtener("Warranty")]);
        cmbTipoServicio.SelectedIndex = 0;

        cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
        cmbServicio.SelectedIndexChanged += (_, _) => RecalcularTotales();
        cmbTipoServicio.SelectedIndexChanged += (_, _) => RecalcularTotales();
        nudInsumos.ValueChanged += (_, _) => RecalcularTotales();

        cmbCliente_SelectedIndexChanged(this, EventArgs.Empty);
        AplicarIdioma();
        RecalcularTotales();
    }

    private void AplicarIdioma()
    {
        Text = _idioma.Obtener("AppointmentTitle");
        lblCliente.Text = _idioma.Obtener("Client");
        lblPaciente.Text = _idioma.Obtener("Patient");
        lblServicio.Text = _idioma.Obtener("Service");
        lblTipoServicio.Text = _idioma.Obtener("ServiceType");
        lblInsumos.Text = _idioma.Obtener("Supplies");
        lblTecnico.Text = _idioma.Obtener("Technician");
        lblFechaHora.Text = _idioma.Obtener("DateTime");
        lblDiagnostico.Text = _idioma.Obtener("Diagnosis");
        btnGuardar.Text = _idioma.Obtener("Save");
        btnCancelar.Text = _idioma.Obtener("Cancel");
    }

    private void cmbCliente_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Aquí podrías filtrar los pacientes por cliente si tu modelo lo requiere.
        RecalcularTotales();
    }

    private void RecalcularTotales()
    {
        if (cmbServicio.SelectedItem is not ServicioCatalogo servicioSeleccionado) return;

        bool esFrecuente = cmbCliente.SelectedItem is Cliente cliente && cliente.EsFrecuente; // Asumiendo que Cliente tiene esta propiedad
        int insumos = (int)nudInsumos.Value;

        // Determinamos el tipo de servicio basado en el índice del ComboBox
        Servicio servicio = cmbTipoServicio.SelectedIndex switch
        {
            1 => new ServicioUrgente(servicioSeleccionado.PrecioBase, _config, insumos, esFrecuente),
            2 => new ServicioGarantia(servicioSeleccionado.PrecioBase, _config, insumos, esFrecuente),
            _ => new ServicioEstandar(servicioSeleccionado.PrecioBase, _config, insumos, esFrecuente)
        };

        decimal subtotal = servicio.CalcularSubtotal();
        decimal impuesto = servicio.CalcularImpuesto();
        decimal total = servicio.CalcularCosto();

        lblResumenCosto.Text = $"Subtotal: {subtotal:C2}\nImpuesto: {impuesto:C2}\nTotal: {total:C2}";
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            if (cmbCliente.SelectedItem is not Cliente cliente ||
                cmbPaciente.SelectedItem is not Paciente paciente ||
                cmbServicio.SelectedItem is not ServicioCatalogo servicio ||
                cmbTecnico.SelectedItem is not Tecnico tecnico)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Recalcular para obtener los valores finales
            bool esFrecuente = cliente.EsFrecuente;
            int insumos = (int)nudInsumos.Value;

            Servicio servicioCalculado = cmbTipoServicio.SelectedIndex switch
            {
                1 => new ServicioUrgente(servicio.PrecioBase, _config, insumos, esFrecuente),
                2 => new ServicioGarantia(servicio.PrecioBase, _config, insumos, esFrecuente),
                _ => new ServicioEstandar(servicio.PrecioBase, _config, insumos, esFrecuente)
            };

            Cita nuevaCita = new()
            {
                IdCliente = cliente.Id,
                IdPaciente = paciente.Id,
                IdServicio = servicio.Id,
                IdTecnico = tecnico.Id,
                FechaHora = dtpFechaHora.Value,
                DuracionMinutos = 60, // Ajusta según tu lógica de negocio
                Diagnostico = txtDiagnostico.Text,
                Subtotal = servicioCalculado.CalcularSubtotal(),
                Impuesto = servicioCalculado.CalcularImpuesto(),
                Total = servicioCalculado.CalcularCosto(),
                Estatus = "Pendiente"
            };

            _citaRepository.Agendar(nuevaCita);

            MessageBox.Show("Cita agendada correctamente.", _idioma.Obtener("Confirmed"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancelar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
