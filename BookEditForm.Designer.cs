namespace BibliotecaApp
{
    partial class BookEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            txtISBN = new TextBox();
            numCopiasTotales = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)numCopiasTotales).BeginInit();
            SuspendLayout();
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(12, 12);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.PlaceholderText = "Título";
            txtTitulo.Size = new Size(260, 23);
            txtTitulo.TabIndex = 0;
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(12, 50);
            txtAutor.Name = "txtAutor";
            txtAutor.PlaceholderText = "Autor";
            txtAutor.Size = new Size(260, 23);
            txtAutor.TabIndex = 1;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(12, 88);
            txtISBN.Name = "txtISBN";
            txtISBN.PlaceholderText = "ISBN";
            txtISBN.Size = new Size(260, 23);
            txtISBN.TabIndex = 2;
            // 
            // numCopiasTotales
            // 
            numCopiasTotales.Location = new Point(12, 126);
            numCopiasTotales.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numCopiasTotales.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCopiasTotales.Name = "numCopiasTotales";
            numCopiasTotales.Size = new Size(120, 23);
            numCopiasTotales.TabIndex = 3;
            numCopiasTotales.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(12, 170);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(140, 170);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // BookEditForm
            // 
            ClientSize = new Size(284, 220);
            Controls.Add(txtTitulo);
            Controls.Add(txtAutor);
            Controls.Add(txtISBN);
            Controls.Add(numCopiasTotales);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Name = "BookEditForm";
            Text = "Agregar/Editar Libro";
            Load += BookEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)numCopiasTotales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.NumericUpDown numCopiasTotales;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
