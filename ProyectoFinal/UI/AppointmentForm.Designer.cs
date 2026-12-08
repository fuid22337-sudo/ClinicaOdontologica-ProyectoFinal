namespace ProyectoFinal.UI;

partial class AppointmentForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblCliente = null!;
    private Label lblPaciente = null!;
    private Label lblServicio = null!;
    private Label lblTecnico = null!;
    private Label lblFechaHora = null!;
    private ComboBox cmbCliente = null!;
    private ComboBox cmbPaciente = null!;
    private ComboBox cmbServicio = null!;
    private ComboBox cmbTecnico = null!;
    private DateTimePicker dtpFechaHora = null!;
    private Button btnGuardar = null!;
    private Button btnCancelar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblCliente = new Label();
        lblPaciente = new Label();
        lblServicio = new Label();
        lblTecnico = new Label();
        lblFechaHora = new Label();
        cmbCliente = new ComboBox();
        cmbPaciente = new ComboBox();
        cmbServicio = new ComboBox();
        cmbTecnico = new ComboBox();
        dtpFechaHora = new DateTimePicker();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();
        //
        // Labels and catalog selectors
        //
        lblCliente.AutoSize = true;
        lblCliente.Location = new Point(20, 20);
        lblCliente.Name = "lblCliente";
        lblCliente.Size = new Size(44, 15);
        lblCliente.TabIndex = 0;
        lblCliente.Text = "Cliente";
        cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCliente.Location = new Point(145, 16);
        cmbCliente.Name = "cmbCliente";
        cmbCliente.Size = new Size(235, 23);
        cmbCliente.TabIndex = 1;
        lblPaciente.AutoSize = true;
        lblPaciente.Location = new Point(20, 60);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Size = new Size(52, 15);
        lblPaciente.TabIndex = 2;
        lblPaciente.Text = "Paciente";
        cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaciente.Location = new Point(145, 56);
        cmbPaciente.Name = "cmbPaciente";
        cmbPaciente.Size = new Size(235, 23);
        cmbPaciente.TabIndex = 3;
        lblServicio.AutoSize = true;
        lblServicio.Location = new Point(20, 100);
        lblServicio.Name = "lblServicio";
        lblServicio.Size = new Size(48, 15);
        lblServicio.TabIndex = 4;
        lblServicio.Text = "Servicio";
        cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbServicio.Location = new Point(145, 96);
        cmbServicio.Name = "cmbServicio";
        cmbServicio.Size = new Size(235, 23);
        cmbServicio.TabIndex = 5;
        lblTecnico.AutoSize = true;
        lblTecnico.Location = new Point(20, 140);
        lblTecnico.Name = "lblTecnico";
        lblTecnico.Size = new Size(48, 15);
        lblTecnico.TabIndex = 6;
        lblTecnico.Text = "Técnico";
        cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTecnico.Location = new Point(145, 136);
        cmbTecnico.Name = "cmbTecnico";
        cmbTecnico.Size = new Size(235, 23);
        cmbTecnico.TabIndex = 7;
        lblFechaHora.AutoSize = true;
        lblFechaHora.Location = new Point(20, 180);
        lblFechaHora.Name = "lblFechaHora";
        lblFechaHora.Size = new Size(74, 15);
        lblFechaHora.TabIndex = 8;
        lblFechaHora.Text = "Fecha y hora";
        dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpFechaHora.Format = DateTimePickerFormat.Custom;
        dtpFechaHora.Location = new Point(145, 176);
        dtpFechaHora.Name = "dtpFechaHora";
        dtpFechaHora.Size = new Size(235, 23);
        dtpFechaHora.TabIndex = 9;
        dtpFechaHora.Value = DateTime.Now.AddHours(1);
        dtpFechaHora.ShowUpDown = true;
        //
        // Buttons
        //
        btnGuardar.Location = new Point(185, 225);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(95, 30);
        btnGuardar.TabIndex = 10;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(285, 225);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(95, 30);
        btnCancelar.TabIndex = 11;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        //
        // AppointmentForm
        //
        AcceptButton = btnGuardar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(410, 275);
        Controls.Add(btnCancelar);
        Controls.Add(btnGuardar);
        Controls.Add(dtpFechaHora);
        Controls.Add(lblFechaHora);
        Controls.Add(cmbTecnico);
        Controls.Add(lblTecnico);
        Controls.Add(cmbServicio);
        Controls.Add(lblServicio);
        Controls.Add(cmbPaciente);
        Controls.Add(lblPaciente);
        Controls.Add(cmbCliente);
        Controls.Add(lblCliente);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AppointmentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Agendar Cita";
        ResumeLayout(false);
        PerformLayout();
    }
}
