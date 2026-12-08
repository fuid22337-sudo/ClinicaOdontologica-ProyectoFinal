namespace ProyectoFinal.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private ComboBox cmbIdioma = null!;
    private Label lblIdioma = null!;
    private Button btnAgendar = null!;
    private Button btnImportarCsv = null!;
    private Button btnExportarCorte = null!;
    private DataGridView dgvCitas = null!;
    private Panel pnlDetalle = null!;
    private Label lblDetalleTitulo = null!;
    private Label lblDetalle = null!;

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
        cmbIdioma = new ComboBox();
        lblIdioma = new Label();
        btnAgendar = new Button();
        btnImportarCsv = new Button();
        btnExportarCorte = new Button();
        dgvCitas = new DataGridView();
        pnlDetalle = new Panel();
        lblDetalleTitulo = new Label();
        lblDetalle = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
        pnlDetalle.SuspendLayout();
        SuspendLayout();
        //
        // cmbIdioma
        //
        cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbIdioma.FormattingEnabled = true;
        cmbIdioma.Items.AddRange(["Español", "English"]);
        cmbIdioma.Location = new Point(84, 16);
        cmbIdioma.Name = "cmbIdioma";
        cmbIdioma.Size = new Size(130, 23);
        cmbIdioma.TabIndex = 0;
        cmbIdioma.SelectedIndexChanged += cmbIdioma_SelectedIndexChanged;
        //
        // lblIdioma
        //
        lblIdioma.AutoSize = true;
        lblIdioma.Location = new Point(18, 19);
        lblIdioma.Name = "lblIdioma";
        lblIdioma.Size = new Size(43, 15);
        lblIdioma.TabIndex = 1;
        lblIdioma.Text = "Idioma:";
        //
        // btnAgendar
        //
        btnAgendar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAgendar.Location = new Point(525, 13);
        btnAgendar.Name = "btnAgendar";
        btnAgendar.Size = new Size(155, 30);
        btnAgendar.TabIndex = 2;
        btnAgendar.Text = "Agendar Cita";
        btnAgendar.UseVisualStyleBackColor = true;
        btnAgendar.Click += btnAgendar_Click;
        //
        // btnImportarCsv
        //
        btnImportarCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnImportarCsv.Location = new Point(690, 13);
        btnImportarCsv.Name = "btnImportarCsv";
        btnImportarCsv.Size = new Size(135, 30);
        btnImportarCsv.TabIndex = 3;
        btnImportarCsv.Text = "Importar CSV";
        btnImportarCsv.UseVisualStyleBackColor = true;
        btnImportarCsv.Click += btnImportarCsv_Click;
        //
        // btnExportarCorte
        //
        btnExportarCorte.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportarCorte.Location = new Point(835, 13);
        btnExportarCorte.Name = "btnExportarCorte";
        btnExportarCorte.Size = new Size(185, 30);
        btnExportarCorte.TabIndex = 4;
        btnExportarCorte.Text = "Exportar Corte de Caja";
        btnExportarCorte.UseVisualStyleBackColor = true;
        btnExportarCorte.Click += btnExportarCorte_Click;
        //
        // dgvCitas
        //
        dgvCitas.AllowUserToAddRows = false;
        dgvCitas.AllowUserToDeleteRows = false;
        dgvCitas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCitas.Location = new Point(18, 60);
        dgvCitas.MultiSelect = false;
        dgvCitas.Name = "dgvCitas";
        dgvCitas.ReadOnly = true;
        dgvCitas.RowHeadersVisible = false;
        dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCitas.Size = new Size(740, 555);
        dgvCitas.TabIndex = 5;
        dgvCitas.CellFormatting += dgvCitas_CellFormatting;
        dgvCitas.SelectionChanged += dgvCitas_SelectionChanged;
        //
        // pnlDetalle
        //
        pnlDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        pnlDetalle.BorderStyle = BorderStyle.FixedSingle;
        pnlDetalle.Controls.Add(lblDetalle);
        pnlDetalle.Controls.Add(lblDetalleTitulo);
        pnlDetalle.Location = new Point(775, 60);
        pnlDetalle.Name = "pnlDetalle";
        pnlDetalle.Size = new Size(245, 555);
        pnlDetalle.TabIndex = 6;
        //
        // lblDetalleTitulo
        //
        lblDetalleTitulo.AutoSize = true;
        lblDetalleTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDetalleTitulo.Location = new Point(14, 14);
        lblDetalleTitulo.Name = "lblDetalleTitulo";
        lblDetalleTitulo.Size = new Size(121, 20);
        lblDetalleTitulo.TabIndex = 0;
        lblDetalleTitulo.Text = "Detalle de la cita";
        //
        // lblDetalle
        //
        lblDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDetalle.Location = new Point(14, 52);
        lblDetalle.Name = "lblDetalle";
        lblDetalle.Size = new Size(215, 475);
        lblDetalle.TabIndex = 1;
        lblDetalle.Text = "Seleccione una cita para ver sus detalles.";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 635);
        Controls.Add(pnlDetalle);
        Controls.Add(dgvCitas);
        Controls.Add(btnExportarCorte);
        Controls.Add(btnImportarCsv);
        Controls.Add(btnAgendar);
        Controls.Add(lblIdioma);
        Controls.Add(cmbIdioma);
        MinimumSize = new Size(900, 500);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Clínica Odontológica";
        ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
        pnlDetalle.ResumeLayout(false);
        pnlDetalle.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
