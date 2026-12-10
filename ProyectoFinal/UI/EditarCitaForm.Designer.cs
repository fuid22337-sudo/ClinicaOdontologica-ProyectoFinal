#pragma warning disable CS1591
#nullable enable

namespace ProyectoFinal.UI;

partial class EditarCitaForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTecnico = null!;
    private Label lblFechaHora = null!;
    private Label lblEstatus = null!;
    private Label lblDiagnostico = null!;
    private ComboBox cmbTecnico = null!;
    private DateTimePicker dtpFechaHora = null!;
    private ComboBox cmbEstatus = null!;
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
        lblTecnico = new Label();
        lblFechaHora = new Label();
        lblEstatus = new Label();
        lblDiagnostico = new Label();
        cmbTecnico = new ComboBox();
        dtpFechaHora = new DateTimePicker();
        cmbEstatus = new ComboBox();
        txtDiagnostico = new TextBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();

        lblTecnico.AutoSize = true;
        lblTecnico.Location = new Point(20, 22);
        cmbTecnico.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTecnico.Location = new Point(140, 19);
        cmbTecnico.Size = new Size(250, 23);

        lblFechaHora.AutoSize = true;
        lblFechaHora.Location = new Point(20, 62);
        dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpFechaHora.Format = DateTimePickerFormat.Custom;
        dtpFechaHora.Location = new Point(140, 59);
        dtpFechaHora.ShowUpDown = true;
        dtpFechaHora.Size = new Size(250, 23);

        lblEstatus.AutoSize = true;
        lblEstatus.Location = new Point(20, 102);
        cmbEstatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstatus.Location = new Point(140, 99);
        cmbEstatus.Size = new Size(250, 23);

        lblDiagnostico.AutoSize = true;
        lblDiagnostico.Location = new Point(20, 142);
        txtDiagnostico.Location = new Point(140, 139);
        txtDiagnostico.Multiline = true;
        txtDiagnostico.Size = new Size(250, 80);

        btnGuardar.Location = new Point(190, 235);
        btnGuardar.Size = new Size(95, 30);
        btnGuardar.Click += btnGuardar_Click;

        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(295, 235);
        btnCancelar.Size = new Size(95, 30);

        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        ClientSize = new Size(415, 285);
        Controls.AddRange([lblTecnico, cmbTecnico, lblFechaHora, dtpFechaHora, lblEstatus, cmbEstatus,
            lblDiagnostico, txtDiagnostico, btnGuardar, btnCancelar]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EditarCitaForm";
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
        PerformLayout();
    }
}