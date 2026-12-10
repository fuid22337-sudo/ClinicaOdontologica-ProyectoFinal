#pragma warning disable CS1591
#nullable enable

namespace ProyectoFinal.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private ComboBox cmbIdioma = null!;
    private Label lblIdioma = null!;
    private Button btnClientes = null!;
    private Button btnAgendar = null!;
    private Button btnEditarCita = null!;
    private Button btnImportarCsv = null!;
    private Button btnExportarCorte = null!;
    private Button btnConfiguracion = null!;
    private DataGridView dgvCitas = null!;
    private Panel pnlDetalle = null!;
    private Label lblDetalleTitulo = null!;
    private Label lblDetalle = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        cmbIdioma = new ComboBox();
        lblIdioma = new Label();
        btnClientes = new Button();
        btnAgendar = new Button();
        btnEditarCita = new Button();
        btnImportarCsv = new Button();
        btnExportarCorte = new Button();
        btnConfiguracion = new Button();
        dgvCitas = new DataGridView();
        pnlDetalle = new Panel();
        lblDetalleTitulo = new Label();
        lblDetalle = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
        pnlDetalle.SuspendLayout();
        SuspendLayout();

        lblIdioma.AutoSize = true;
        lblIdioma.Location = new Point(18, 19);
        lblIdioma.Text = "Idioma:";

        cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbIdioma.Items.AddRange(["Español", "English"]);
        cmbIdioma.Location = new Point(76, 16);
        cmbIdioma.Size = new Size(105, 23);
        cmbIdioma.TabIndex = 0;
        cmbIdioma.SelectedIndexChanged += cmbIdioma_SelectedIndexChanged;

        btnClientes.Location = new Point(195, 13);
        btnClientes.Size = new Size(145, 30);
        btnClientes.TabIndex = 1;
        btnClientes.Click += btnClientes_Click;

        btnAgendar.Location = new Point(348, 13);
        btnAgendar.Size = new Size(135, 30);
        btnAgendar.TabIndex = 2;
        btnAgendar.Click += btnAgendar_Click;

        btnEditarCita.Location = new Point(491, 13);
        btnEditarCita.Size = new Size(130, 30);
        btnEditarCita.TabIndex = 3;
        btnEditarCita.Click += btnEditarCita_Click;

        btnImportarCsv.Location = new Point(629, 13);
        btnImportarCsv.Size = new Size(115, 30);
        btnImportarCsv.TabIndex = 4;
        btnImportarCsv.Click += btnImportarCsv_Click;

        btnExportarCorte.Location = new Point(752, 13);
        btnExportarCorte.Size = new Size(155, 30);
        btnExportarCorte.TabIndex = 5;
        btnExportarCorte.Click += btnExportarCorte_Click;

        btnConfiguracion.Location = new Point(915, 13);
        btnConfiguracion.Size = new Size(115, 30);
        btnConfiguracion.TabIndex = 6;
        btnConfiguracion.Click += btnConfiguracion_Click;

        dgvCitas.AllowUserToAddRows = false;
        dgvCitas.AllowUserToDeleteRows = false;
        dgvCitas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCitas.Location = new Point(18, 60);
        dgvCitas.MultiSelect = false;
        dgvCitas.ReadOnly = true;
        dgvCitas.RowHeadersVisible = false;
        dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCitas.Size = new Size(740, 555);
        dgvCitas.TabIndex = 7;
        dgvCitas.CellFormatting += dgvCitas_CellFormatting;
        dgvCitas.SelectionChanged += dgvCitas_SelectionChanged;

        pnlDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        pnlDetalle.BorderStyle = BorderStyle.FixedSingle;
        pnlDetalle.Controls.Add(lblDetalle);
        pnlDetalle.Controls.Add(lblDetalleTitulo);
        pnlDetalle.Location = new Point(775, 60);
        pnlDetalle.Size = new Size(255, 555);
        pnlDetalle.TabIndex = 8;

        lblDetalleTitulo.AutoSize = true;
        lblDetalleTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDetalleTitulo.Location = new Point(14, 14);

        lblDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDetalle.Location = new Point(14, 48);
        lblDetalle.Size = new Size(225, 490);

        ClientSize = new Size(1050, 635);
        Controls.AddRange([pnlDetalle, dgvCitas, btnConfiguracion, btnExportarCorte, btnImportarCsv,
            btnEditarCita, btnAgendar, btnClientes, lblIdioma, cmbIdioma]);
        MinimumSize = new Size(1060, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
        pnlDetalle.ResumeLayout(false);
        pnlDetalle.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}