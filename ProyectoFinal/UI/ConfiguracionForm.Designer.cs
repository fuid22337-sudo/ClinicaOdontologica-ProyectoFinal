#pragma warning disable CS1591
#nullable enable

namespace ProyectoFinal.UI;

partial class ConfiguracionForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblNombreClinica = null!;
    private Label lblTasaImpuesto = null!;
    private Label lblMoneda = null!;
    private Label lblApertura = null!;
    private Label lblCierre = null!;
    private Label lblIdiomaDefecto = null!;
    private TextBox txtNombreClinica = null!;
    private NumericUpDown nudTasaImpuesto = null!;
    private TextBox txtMoneda = null!;
    private TextBox txtApertura = null!;
    private TextBox txtCierre = null!;
    private ComboBox cmbIdiomaDefecto = null!;
    private Button btnGuardar = null!;
    private Button btnCancelar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblNombreClinica = new Label();
        lblTasaImpuesto = new Label();
        lblMoneda = new Label();
        lblApertura = new Label();
        lblCierre = new Label();
        lblIdiomaDefecto = new Label();
        txtNombreClinica = new TextBox();
        nudTasaImpuesto = new NumericUpDown();
        txtMoneda = new TextBox();
        txtApertura = new TextBox();
        txtCierre = new TextBox();
        cmbIdiomaDefecto = new ComboBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)nudTasaImpuesto).BeginInit();
        SuspendLayout();

        lblNombreClinica.AutoSize = true;
        lblNombreClinica.Location = new Point(20, 22);
        lblNombreClinica.Text = "Nombre comercial";

        txtNombreClinica.Location = new Point(175, 19);
        txtNombreClinica.Size = new Size(235, 23);
        txtNombreClinica.TabIndex = 0;

        lblTasaImpuesto.AutoSize = true;
        lblTasaImpuesto.Location = new Point(20, 62);
        lblTasaImpuesto.Text = "Tasa de impuesto";

        nudTasaImpuesto.DecimalPlaces = 2;
        nudTasaImpuesto.Increment = 0.01M;
        nudTasaImpuesto.Location = new Point(175, 59);
        nudTasaImpuesto.Maximum = 1M;
        nudTasaImpuesto.Size = new Size(100, 23);
        nudTasaImpuesto.TabIndex = 1;

        lblMoneda.AutoSize = true;
        lblMoneda.Location = new Point(20, 102);
        lblMoneda.Text = "Moneda";

        txtMoneda.Location = new Point(175, 99);
        txtMoneda.MaxLength = 5;
        txtMoneda.Size = new Size(100, 23);
        txtMoneda.TabIndex = 2;

        lblApertura.AutoSize = true;
        lblApertura.Location = new Point(20, 142);
        lblApertura.Text = "Horario de apertura";

        txtApertura.Location = new Point(175, 139);
        txtApertura.MaxLength = 5;
        txtApertura.Size = new Size(100, 23);
        txtApertura.TabIndex = 3;

        lblCierre.AutoSize = true;
        lblCierre.Location = new Point(20, 182);
        lblCierre.Text = "Horario de cierre";

        txtCierre.Location = new Point(175, 179);
        txtCierre.MaxLength = 5;
        txtCierre.Size = new Size(100, 23);
        txtCierre.TabIndex = 4;

        lblIdiomaDefecto.AutoSize = true;
        lblIdiomaDefecto.Location = new Point(20, 222);
        lblIdiomaDefecto.Text = "Idioma por defecto";

        cmbIdiomaDefecto.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbIdiomaDefecto.Items.AddRange(["Español", "English"]);
        cmbIdiomaDefecto.Location = new Point(175, 219);
        cmbIdiomaDefecto.Size = new Size(140, 23);
        cmbIdiomaDefecto.TabIndex = 5;

        btnGuardar.Location = new Point(210, 268);
        btnGuardar.Size = new Size(95, 30);
        btnGuardar.TabIndex = 6;
        btnGuardar.Text = "Guardar";
        btnGuardar.Click += btnGuardar_Click;

        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(315, 268);
        btnCancelar.Size = new Size(95, 30);
        btnCancelar.TabIndex = 7;
        btnCancelar.Text = "Cancelar";

        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        ClientSize = new Size(435, 318);
        Controls.AddRange([lblNombreClinica, txtNombreClinica, lblTasaImpuesto, nudTasaImpuesto,
            lblMoneda, txtMoneda, lblApertura, txtApertura, lblCierre, txtCierre,
            lblIdiomaDefecto, cmbIdiomaDefecto, btnGuardar, btnCancelar]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConfiguracionForm";
        StartPosition = FormStartPosition.CenterParent;
        ((System.ComponentModel.ISupportInitialize)nudTasaImpuesto).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}