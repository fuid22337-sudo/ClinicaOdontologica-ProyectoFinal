#pragma warning disable CS1591
#nullable enable

namespace ProyectoFinal.UI;

partial class ImportarCsvForm
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dgvVistaPrevia = null!;
    private TextBox txtBitacora = null!;
    private Button btnConfirmar = null!;
    private Button btnCancelar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dgvVistaPrevia = new DataGridView();
        txtBitacora = new TextBox();
        btnConfirmar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).BeginInit();
        SuspendLayout();

        // dgvVistaPrevia
        dgvVistaPrevia.AllowUserToAddRows = false;
        dgvVistaPrevia.AllowUserToDeleteRows = false;
        dgvVistaPrevia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvVistaPrevia.Location = new Point(16, 16);
        dgvVistaPrevia.ReadOnly = true;
        dgvVistaPrevia.RowHeadersVisible = false;
        dgvVistaPrevia.Size = new Size(620, 230);
        dgvVistaPrevia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // txtBitacora
        txtBitacora.Location = new Point(16, 258);
        txtBitacora.Multiline = true;
        txtBitacora.ReadOnly = true;
        txtBitacora.ScrollBars = ScrollBars.Vertical;
        txtBitacora.Size = new Size(620, 110);
        txtBitacora.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // btnConfirmar
        btnConfirmar.Location = new Point(430, 382);
        btnConfirmar.Size = new Size(98, 30);
        btnConfirmar.Text = "Guardar";
        btnConfirmar.UseVisualStyleBackColor = true;
        btnConfirmar.Click += btnConfirmar_Click;
        btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // btnCancelar
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(538, 382);
        btnCancelar.Size = new Size(98, 30);
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // ImportarCsvForm
        ClientSize = new Size(652, 426);
        Controls.AddRange([dgvVistaPrevia, txtBitacora, btnConfirmar, btnCancelar]);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ImportarCsvForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Previsualización de Importación CSV";
        ((System.ComponentModel.ISupportInitialize)dgvVistaPrevia).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}