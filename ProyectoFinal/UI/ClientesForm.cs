using ProyectoFinal.Models;
using ProyectoFinal.Repositories;
using ProyectoFinal.Services;

namespace ProyectoFinal.UI;

/// <summary>
/// Módulo CRUD maestro-detalle para administrar clientes y sus pacientes asociados en SQL Server.
/// </summary>
public partial class ClientesForm : Form
{
    private readonly CatalogoRepository _catalogoRepository = null!;
    private readonly IdiomaService _idioma = null!;
    private List<Cliente> _clientes = [];
    private List<Paciente> _todosPacientes = [];
    private int? _idClienteEditando;
    private int? _idPacienteEditando;

    /// <summary>Constructor predeterminado para el diseñador visual.</summary>
    public ClientesForm() => InitializeComponent();

    /// <summary>
    /// Inicializa el módulo CRUD de clientes y pacientes.
    /// </summary>
    /// <param name="catalogoRepository">Repositorio de acceso a datos de catálogos.</param>
    /// <param name="idioma">Servicio de internacionalización dinámica.</param>
    public ClientesForm(CatalogoRepository catalogoRepository, IdiomaService idioma)
    {
        _catalogoRepository = catalogoRepository;
        _idioma = idioma;
        InitializeComponent();
        AplicarIdioma();
        CargarDatos();
    }

    /// <summary>Traduce etiquetas, botones y encabezados de tabla al idioma activo.</summary>
    private void AplicarIdioma()
    {
        Text = _idioma.Obtener("Clients");
        lblBuscar.Text = _idioma.Obtener("Search");
        grpCliente.Text = _idioma.Obtener("Client");
        lblNombreCliente.Text = _idioma.Obtener("Client");
        lblTelefono.Text = _idioma.Obtener("Phone");
        lblCorreo.Text = _idioma.Obtener("Email");
        chkFrecuente.Text = _idioma.Obtener("FrequentClient");
        btnGuardarCliente.Text = _idioma.Obtener("Save");
        btnLimpiarCliente.Text = _idioma.Obtener("Cancel");
        btnEliminarCliente.Text = _idioma.Obtener("Delete");

        grpPaciente.Text = _idioma.Obtener("Patient");
        lblNombrePaciente.Text = _idioma.Obtener("Patient");
        lblNotas.Text = _idioma.Obtener("AllergiesNotes");
        btnGuardarPaciente.Text = _idioma.Obtener("Save");
        btnLimpiarPaciente.Text = _idioma.Obtener("Cancel");
        btnEliminarPaciente.Text = _idioma.Obtener("Delete");
    }

    /// <summary>Recarga clientes y pacientes desde SQL Server aplicando el filtro de búsqueda.</summary>
    private void CargarDatos()
    {
        _clientes = _catalogoRepository.ObtenerClientes(txtBuscar.Text);
        _todosPacientes = _catalogoRepository.ObtenerPacientes();

        dgvClientes.DataSource = null;
        dgvClientes.DataSource = _clientes;
        ConfigurarColumnasClientes();
        FiltrarPacientesSeleccionado();
    }

    /// <summary>Configura visibilidad y encabezados traducidos de la tabla de clientes.</summary>
    private void ConfigurarColumnasClientes()
    {
        if (dgvClientes.Columns.Contains("Id")) dgvClientes.Columns["Id"]!.Visible = false;
        if (dgvClientes.Columns.Contains("Activo")) dgvClientes.Columns["Activo"]!.Visible = false;
        if (dgvClientes.Columns.Contains("Nombre")) dgvClientes.Columns["Nombre"]!.HeaderText = _idioma.Obtener("Client");
        if (dgvClientes.Columns.Contains("Telefono")) dgvClientes.Columns["Telefono"]!.HeaderText = _idioma.Obtener("Phone");
        if (dgvClientes.Columns.Contains("Correo")) dgvClientes.Columns["Correo"]!.HeaderText = _idioma.Obtener("Email");
        if (dgvClientes.Columns.Contains("EsFrecuente")) dgvClientes.Columns["EsFrecuente"]!.HeaderText = _idioma.Obtener("FrequentClient");
    }

    /// <summary>Filtra y muestra los pacientes vinculados al cliente actualmente seleccionado.</summary>
    private void FiltrarPacientesSeleccionado()
    {
        if (dgvClientes.CurrentRow?.DataBoundItem is not Cliente cliente)
        {
            dgvPacientes.DataSource = null;
            return;
        }

        List<Paciente> asociados = _todosPacientes.Where(p => p.IdCliente == cliente.Id).ToList();
        dgvPacientes.DataSource = null;
        dgvPacientes.DataSource = asociados;

        if (dgvPacientes.Columns.Contains("Id")) dgvPacientes.Columns["Id"]!.Visible = false;
        if (dgvPacientes.Columns.Contains("IdCliente")) dgvPacientes.Columns["IdCliente"]!.Visible = false;
        if (dgvPacientes.Columns.Contains("Activo")) dgvPacientes.Columns["Activo"]!.Visible = false;
        if (dgvPacientes.Columns.Contains("Nombre")) dgvPacientes.Columns["Nombre"]!.HeaderText = _idioma.Obtener("Patient");
        if (dgvPacientes.Columns.Contains("NotasClinicas")) dgvPacientes.Columns["NotasClinicas"]!.HeaderText = _idioma.Obtener("AllergiesNotes");
    }

    private void txtBuscar_TextChanged(object? sender, EventArgs e) => CargarDatos();

    private void dgvClientes_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvClientes.CurrentRow?.DataBoundItem is Cliente cliente)
        {
            _idClienteEditando = cliente.Id;
            txtNombreCliente.Text = cliente.Nombre;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Correo;
            chkFrecuente.Checked = cliente.EsFrecuente;
        }
        LimpiarCamposPaciente();
        FiltrarPacientesSeleccionado();
    }

    private void dgvPacientes_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvPacientes.CurrentRow?.DataBoundItem is Paciente paciente)
        {
            _idPacienteEditando = paciente.Id;
            txtNombrePaciente.Text = paciente.Nombre;
            txtNotas.Text = paciente.NotasClinicas;
        }
    }

    private void btnGuardarCliente_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombreCliente.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
        {
            MessageBox.Show(_idioma.Obtener("InvalidAppointment"), _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Cliente entidad = new()
            {
                Id = _idClienteEditando ?? 0,
                Nombre = txtNombreCliente.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                EsFrecuente = chkFrecuente.Checked
            };

            if (_idClienteEditando.HasValue)
                _catalogoRepository.ActualizarCliente(entidad);
            else
                _catalogoRepository.InsertarCliente(entidad);

            LimpiarCamposCliente();
            CargarDatos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnEliminarCliente_Click(object? sender, EventArgs e)
    {
        if (dgvClientes.CurrentRow?.DataBoundItem is not Cliente cliente) return;
        try
        {
            _catalogoRepository.EliminarClienteLogico(cliente.Id);
            LimpiarCamposCliente();
            CargarDatos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGuardarPaciente_Click(object? sender, EventArgs e)
    {
        if (dgvClientes.CurrentRow?.DataBoundItem is not Cliente cliente || string.IsNullOrWhiteSpace(txtNombrePaciente.Text))
        {
            MessageBox.Show(_idioma.Obtener("InvalidAppointment"), _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Paciente entidad = new()
            {
                Id = _idPacienteEditando ?? 0,
                IdCliente = cliente.Id,
                Nombre = txtNombrePaciente.Text,
                NotasClinicas = txtNotas.Text
            };

            if (_idPacienteEditando.HasValue)
                _catalogoRepository.ActualizarPaciente(entidad);
            else
                _catalogoRepository.InsertarPaciente(entidad);

            LimpiarCamposPaciente();
            CargarDatos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnEliminarPaciente_Click(object? sender, EventArgs e)
    {
        if (dgvPacientes.CurrentRow?.DataBoundItem is not Paciente paciente) return;
        try
        {
            _catalogoRepository.EliminarPacienteLogico(paciente.Id);
            LimpiarCamposPaciente();
            CargarDatos();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _idioma.Obtener("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLimpiarCliente_Click(object? sender, EventArgs e) => LimpiarCamposCliente();
    private void btnLimpiarPaciente_Click(object? sender, EventArgs e) => LimpiarCamposPaciente();

    private void LimpiarCamposCliente()
    {
        _idClienteEditando = null;
        txtNombreCliente.Clear();
        txtTelefono.Clear();
        txtCorreo.Clear();
        chkFrecuente.Checked = false;
    }

    private void LimpiarCamposPaciente()
    {
        _idPacienteEditando = null;
        txtNombrePaciente.Clear();
        txtNotas.Clear();
    }
}