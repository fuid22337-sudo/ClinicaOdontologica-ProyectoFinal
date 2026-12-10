#pragma warning disable CS1591
#nullable enable

namespace ProyectoFinal.UI;

partial class ClientesForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblBuscar = null!;
    private TextBox txtBuscar = null!;
    private DataGridView dgvClientes = null!;
    private DataGridView dgvPacientes = null!;
    private GroupBox grpCliente = null!;
    private Label lblNombreCliente = null!;
    private Label lblTelefono = null!;
    private Label lblCorreo = null!;
    private TextBox txtNombreCliente = null!;
    private TextBox txtTelefono = null!;
    private TextBox txtCorreo = null!;
    private CheckBox chkFrecuente = null!;
    private Button btnGuardarCliente = null!;
    private Button btnLimpiarCliente = null!;
    private Button btnEliminarCliente = null!;
    private GroupBox grpPaciente = null!;
    private Label lblNombrePaciente = null!;
    private Label lblNotas = null!;
    private TextBox txtNombrePaciente = null!;
    private TextBox txtNotas = null!;
    private Button btnGuardarPaciente = null!;
    private Button btnLimpiarPaciente = null!;
    private Button btnEliminarPaciente = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        dgvClientes = new DataGridView();
        dgvPacientes = new DataGridView();
        grpCliente = new GroupBox();
        lblNombreCliente = new Label();
        lblTelefono = new Label();
        lblCorreo = new Label();
        txtNombreCliente = new TextBox();
        txtTelefono = new TextBox();
        txtCorreo = new TextBox();
        chkFrecuente = new CheckBox();
        btnGuardarCliente = new Button();
        btnLimpiarCliente = new Button();
        btnEliminarCliente = new Button();
        grpPaciente = new GroupBox();
        lblNombrePaciente = new Label();
        lblNotas = new Label();
        txtNombrePaciente = new TextBox();
        txtNotas = new TextBox();
        btnGuardarPaciente = new Button();
        btnLimpiarPaciente = new Button();
        btnEliminarPaciente = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
        grpCliente.SuspendLayout();
        grpPaciente.SuspendLayout();
        SuspendLayout();

        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(16, 18);
        lblBuscar.Text = "Buscar:";

        txtBuscar.Location = new Point(80, 15);
        txtBuscar.Size = new Size(340, 23);
        txtBuscar.TextChanged += txtBuscar_TextChanged;

        dgvClientes.AllowUserToAddRows = false;
        dgvClientes.AllowUserToDeleteRows = false;
        dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvClientes.Location = new Point(16, 48);
        dgvClientes.MultiSelect = false;
        dgvClientes.ReadOnly = true;
        dgvClientes.RowHeadersVisible = false;
        dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvClientes.Size = new Size(495, 250);
        dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;

        dgvPacientes.AllowUserToAddRows = false;
        dgvPacientes.AllowUserToDeleteRows = false;
        dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPacientes.Location = new Point(525, 48);
        dgvPacientes.MultiSelect = false;
        dgvPacientes.ReadOnly = true;
        dgvPacientes.RowHeadersVisible = false;
        dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPacientes.Size = new Size(445, 250);
        dgvPacientes.SelectionChanged += dgvPacientes_SelectionChanged;

        // Grupo Cliente
        grpCliente.Location = new Point(16, 310);
        grpCliente.Size = new Size(495, 210);
        grpCliente.Text = "Cliente";

        lblNombreCliente.AutoSize = true;
        lblNombreCliente.Location = new Point(15, 30);
        txtNombreCliente.Location = new Point(120, 27);
        txtNombreCliente.Size = new Size(350, 23);

        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(15, 65);
        txtTelefono.Location = new Point(120, 62);
        txtTelefono.Size = new Size(160, 23);

        lblCorreo.AutoSize = true;
        lblCorreo.Location = new Point(15, 100);
        txtCorreo.Location = new Point(120, 97);
        txtCorreo.Size = new Size(350, 23);

        chkFrecuente.AutoSize = true;
        chkFrecuente.Location = new Point(120, 132);

        btnGuardarCliente.Location = new Point(120, 165);
        btnGuardarCliente.Size = new Size(105, 30);
        btnGuardarCliente.Click += btnGuardarCliente_Click;

        btnLimpiarCliente.Location = new Point(235, 165);
        btnLimpiarCliente.Size = new Size(105, 30);
        btnLimpiarCliente.Click += btnLimpiarCliente_Click;

        btnEliminarCliente.Location = new Point(350, 165);
        btnEliminarCliente.Size = new Size(120, 30);
        btnEliminarCliente.Click += btnEliminarCliente_Click;

        grpCliente.Controls.AddRange([lblNombreCliente, txtNombreCliente, lblTelefono, txtTelefono,
            lblCorreo, txtCorreo, chkFrecuente, btnGuardarCliente, btnLimpiarCliente, btnEliminarCliente]);

        // Grupo Paciente
        grpPaciente.Location = new Point(525, 310);
        grpPaciente.Size = new Size(445, 210);
        grpPaciente.Text = "Paciente";

        lblNombrePaciente.AutoSize = true;
        lblNombrePaciente.Location = new Point(15, 30);
        txtNombrePaciente.Location = new Point(140, 27);
        txtNombrePaciente.Size = new Size(285, 23);

        lblNotas.AutoSize = true;
        lblNotas.Location = new Point(15, 65);
        txtNotas.Location = new Point(140, 62);
        txtNotas.Multiline = true;
        txtNotas.Size = new Size(285, 85);

        btnGuardarPaciente.Location = new Point(105, 165);
        btnGuardarPaciente.Size = new Size(100, 30);
        btnGuardarPaciente.Click += btnGuardarPaciente_Click;

        btnLimpiarPaciente.Location = new Point(215, 165);
        btnLimpiarPaciente.Size = new Size(100, 30);
        btnLimpiarPaciente.Click += btnLimpiarPaciente_Click;

        btnEliminarPaciente.Location = new Point(325, 165);
        btnEliminarPaciente.Size = new Size(100, 30);
        btnEliminarPaciente.Click += btnEliminarPaciente_Click;

        grpPaciente.Controls.AddRange([lblNombrePaciente, txtNombrePaciente, lblNotas, txtNotas,
            btnGuardarPaciente, btnLimpiarPaciente, btnEliminarPaciente]);

        ClientSize = new Size(988, 536);
        Controls.AddRange([lblBuscar, txtBuscar, dgvClientes, dgvPacientes, grpCliente, grpPaciente]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ClientesForm";
        StartPosition = FormStartPosition.CenterParent;
        ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
        grpCliente.ResumeLayout(false);
        grpCliente.PerformLayout();
        grpPaciente.ResumeLayout(false);
        grpPaciente.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}