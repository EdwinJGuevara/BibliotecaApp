using System.Windows.Forms.DataVisualization.Charting;

namespace BibliotecaApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEditar;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ChartArea chartArea3 = new ChartArea();
            dataGridView1 = new DataGridView();
            chart1 = new Chart();
            btnReload = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(760, 250);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // chart1
            // 
            chartArea3.Name = "Main";
            chart1.ChartAreas.Add(chartArea3);
            chart1.Location = new Point(12, 280);
            chart1.Name = "chart1";
            chart1.Size = new Size(760, 200);
            chart1.TabIndex = 1;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // btnReload
            // 
            btnReload.Location = new Point(12, 500);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(120, 30);
            btnReload.TabIndex = 2;
            btnReload.Text = "Recargar Libros";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;

            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnAgregar.Location = new System.Drawing.Point(150, 500);
            this.btnAgregar.Size = new System.Drawing.Size(100, 30);
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Click += BtnAgregar_Click;
            this.Controls.Add(this.btnAgregar);

            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEditar.Location = new System.Drawing.Point(270, 500);
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += BtnEditar_Click;
            this.Controls.Add(this.btnEditar);
            // 
            // Form1
            // 
            ClientSize = new Size(784, 561);
            Controls.Add(btnReload);
            Controls.Add(chart1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Gestión de Biblioteca";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnReload;
    }
}

