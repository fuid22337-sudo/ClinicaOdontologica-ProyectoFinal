#pragma warning disable CS1591
#pragma warning disable CS8669

namespace ProyectoFinal.UI;

partial class AppointmentForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblCliente = null!;
    private Label lblPaciente = null!;
    private Label lblServicio = null!;
    private Label lblTipoServicio = null!;
    private Label lblInsumos = null!;
    private Label lblTecnico = null!;
    private Label lblFechaHora = null!;
    private Label lblDiagnostico = null!;
    private Label lblResumenCosto = null!;
    private ComboBox cmbCliente = null!;
    private ComboBox cmbPaciente = null!;
    private ComboBox cmbServicio = null!;
    private ComboBox cmbTipoServicio = null!;
    private NumericUpDown nudInsumos = null!;
    private ComboBox cmbTecnico = null!;
    private DateTimePicker dtpFechaHora = null!;
    private TextBox txtDiagnostico = null!;
    private Button btnGuardar = null!;
    private Button btnCancelar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblCliente = new Label();
        lblPaciente = new Label();
        lblServicio = new Label();
        lblTipoServicio = new Label();
        lblInsumos = new Label();
        lblTecnico = new Label();
        lblFechaHora = new Label();
        lblDiagnostico = new Label();
        lblResumenCosto = new Label();
        cmbCliente = new ComboBox();
        cmbPaciente = new ComboBox();
        cmbServicio = new ComboBox();
        cmbTipoServicio = new ComboBox();
        nudInsumos = new NumericUpDown();
        cmbTecnico = new ComboBox();
        dtpFechaHora = new DateTimePicker();
        txtDiagnostico = new TextBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)nudInsumos).BeginInit();
        SuspendLayout();

        // lblCliente
        lblCliente.AutoSize = true;
        lblCliente.Location = new Point(20, 20);
        lblCliente.Text = "Cliente:";

        // cmbCliente
        cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCliente.Location = new Point(155, 16);
        cmbCliente.Size = new Size(255, 23);

        // lblPaciente
        lblPaciente.AutoSize = true;
        lblPaciente.Location = new Point(20, 56);
        lblPaciente.Text = "Paciente:";

        // cmbPaciente
        cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaciente.Location = new Point(155, 52);
        cmbPaciente.Size = new Size(255, 23);

        // lblServicio
        lblServicio.AutoSize = true;
        lblServicio.Location = new Point(20, 92);
        lblServicio.Text = "Servicio:";

        // cmbServicio
        cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbServicio.Location = new Point(155, 88);
        cmbServicio.Size = new Size(255, 23);

        // lblTipoServicio
        lblTipoServicio.AutoSize = true;
        lblTipoServicio.Location = new Point(20, 128);
        lblTipoServicio.Text = "Tipo de Servicio:";

        // cmbTipoServicio
        cmbTipoServicio.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipoServicio.Location = new Point(155, 124);
        cmbTipoServicio.Size = new Size(255, 23);

        // lblInsumos
        lblInsumos.AutoSize = true;
        lblInsumos.Location = new Point(20, 164);
        lblInsumos.Text = "Insumos:";

        // nudInsumos
        nudInsumos.Location = new Point(155, 160);
        nudInsumos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudInsumos.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        nudInsumos.Value = new decimal(new int[] { 1, 0, 0, 0 });
        nudInsumos.Size = new Size(255, 23);

        // lblTecnico
        lblTecnico.AutoSize = true;
        lblTecnico.Location = new Point(20, 200);
        lblTecnico.Text = "Técnico:";

        // cmbTecnico
        cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTecnico.Location = new Point(155, 196);
        cmbTecnico.Size = new Size(255, 23);

        // lblFechaHora
        lblFechaHora.AutoSize = true;
        lblFechaHora.Location = new Point(20, 236);
        lblFechaHora.Text = "Fecha y Hora:";

        // dtpFechaHora
        dtpFechaHora.Format = DateTimePickerFormat.Custom;
        dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpFechaHora.ShowUpDown = true;
        dtpFechaHora.Location = new Point(155, 232);
        dtpFechaHora.Size = new Size(255, 23);

        // lblDiagnostico
        lblDiagnostico.AutoSize = true;
        lblDiagnostico.Location = new Point(20, 272);
        lblDiagnostico.Text = "Diagnóstico:";

        // txtDiagnostico
        txtDiagnostico.Location = new Point(155, 268);
        txtDiagnostico.Multiline = true;
        txtDiagnostico.Size = new Size(255, 60);

        // lblResumenCosto
        lblResumenCosto.AutoSize = true;
        lblResumenCosto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblResumenCosto.Location = new Point(20, 345);
        lblResumenCosto.Size = new Size(300, 60);

        // btnGuardar
        btnGuardar.Location = new Point(230, 420);
        btnGuardar.Size = new Size(85, 30);
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;

        // btnCancelar
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(325, 420);
        btnCancelar.Size = new Size(85, 30);
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click += btnCancelar_Click;

        // AppointmentForm
        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        ClientSize = new Size(434, 470);
        Controls.Add(lblResumenCosto);
        Controls.Add(txtDiagnostico);
        Controls.Add(lblDiagnostico);
        Controls.Add(dtpFechaHora);
        Controls.Add(lblFechaHora);
        Controls.Add(cmbTecnico);
        Controls.Add(lblTecnico);
        Controls.Add(nudInsumos);
        Controls.Add(lblInsumos);
        Controls.Add(cmbTipoServicio);
        Controls.Add(lblTipoServicio);
        Controls.Add(cmbServicio);
        Controls.Add(lblServicio);
        Controls.Add(cmbPaciente);
        Controls.Add(lblPaciente);
        Controls.Add(cmbCliente);
        Controls.Add(lblCliente);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Agendar Cita";
        ((System.ComponentModel.ISupportInitialize)nudInsumos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
