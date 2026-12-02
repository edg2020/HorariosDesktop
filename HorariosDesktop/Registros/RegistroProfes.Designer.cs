using System;
using System.Drawing;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class RegistroProfes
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
            this.headerPanel = new Panel();
            this.tituloLabel = new Label();
            this.descripcionLabel = new Label();

            this.contentPanel = new Panel();
            this.tablaPanel = new Panel();

            this.dataGridView1 = new DataGridView();

            this.btnImportarProfes = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();

            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.tablaPanel.SuspendLayout();
            this.SuspendLayout();

            // HEADER PANEL
            this.headerPanel.BackColor =
                Color.FromArgb(250, 250, 250);

            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Height = 100;

            this.headerPanel.Controls.Add(this.tituloLabel);
            this.headerPanel.Controls.Add(this.descripcionLabel);
            this.headerPanel.Controls.Add(this.btnImportarProfes);

            // TITULO
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.Font =
                new Font("Segoe UI Semibold", 20F);

            this.tituloLabel.ForeColor =
                Color.FromArgb(9, 9, 11);

            this.tituloLabel.Location = new Point(24, 17);
            this.tituloLabel.Text = "Profesores";

            // DESCRIPCION
            this.descripcionLabel.AutoSize = true;
            this.descripcionLabel.Font =
                new Font("Segoe UI", 9.5F);
            this.descripcionLabel.ForeColor =
                Color.FromArgb(113, 113, 122);
            this.descripcionLabel.Location = new Point(27, 62);
            this.descripcionLabel.Text =
                "Consulta y gestiona los profesores.";

            // BOTÓN IMPORTAR PROFES
            this.btnImportarProfes.AutoSize = true;
            this.btnImportarProfes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnImportarProfes.Font = new Font("Segoe UI Semibold", 9.5F);
            this.btnImportarProfes.ForeColor = Color.White;
            this.btnImportarProfes.BackColor = Color.FromArgb(9, 9, 11);
            this.btnImportarProfes.FlatStyle = FlatStyle.Flat;
            this.btnImportarProfes.FlatAppearance.BorderSize = 0;
            this.btnImportarProfes.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 39, 42);
            this.btnImportarProfes.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 24, 27);
            this.btnImportarProfes.Padding = new Padding(14, 0, 14, 0);
            this.btnImportarProfes.Size = new Size(150, 36);
            this.btnImportarProfes.Location = new Point(
                this.headerPanel.Width - 24 - this.btnImportarProfes.Width, 22);
            this.btnImportarProfes.Text = "Importar Profesores";
            this.btnImportarProfes.Cursor = Cursors.Hand;
            this.btnImportarProfes.Click += new EventHandler(this.btnImportarProfes_Click);

            // CONTENT PANEL
            this.contentPanel.BackColor =
                Color.FromArgb(250, 250, 250);

            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Padding = new Padding(24, 10, 24, 24);

            this.contentPanel.Controls.Add(this.tablaPanel);

            // TABLA PANEL
            this.tablaPanel.BackColor = Color.White;
            this.tablaPanel.Dock = DockStyle.Fill;
            this.tablaPanel.Padding = new Padding(1);

            this.tablaPanel.Controls.Add(this.dataGridView1);

            // DATAGRIDVIEW
            this.dataGridView1.Dock = DockStyle.Fill;
            this.dataGridView1.Name = "dataGridView1";

            this.dataGridView1.BackgroundColor = Color.White;
            this.dataGridView1.BorderStyle = BorderStyle.None;

            this.dataGridView1.GridColor =
                Color.FromArgb(244, 244, 245);

            this.dataGridView1.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            this.dataGridView1.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            this.dataGridView1.EnableHeadersVisualStyles = false;

            this.dataGridView1.RowHeadersVisible = false;

            // CABECERA
            this.dataGridView1.ColumnHeadersHeight = 48;

            this.dataGridView1.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(250, 250, 250);

            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(113, 113, 122);

            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 9F);

            this.dataGridView1.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(12, 0, 12, 0);

            this.dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(250, 250, 250);

            // CELDAS
            this.dataGridView1.DefaultCellStyle.BackColor = Color.White;

            this.dataGridView1.DefaultCellStyle.ForeColor =
                Color.FromArgb(24, 24, 27);

            this.dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            this.dataGridView1.DefaultCellStyle.Padding =
                new Padding(12, 4, 12, 4);

            this.dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(244, 244, 245);

            this.dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(24, 24, 27);

            // FILAS
            this.dataGridView1.RowTemplate.Height = 48;

            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;

            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;

            this.dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.ReadOnly = true;

            this.dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.dataGridView1.ScrollBars =
                ScrollBars.Vertical;

            this.dataGridView1.TabIndex = 0;

            // FORMULARIO
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = Color.FromArgb(250, 250, 250);

            this.ClientSize = new Size(1000, 600);

            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);

            this.DoubleBuffered = true;

            this.Name = "RegistroProfes";
            this.Text = "Registro de profesores";

            this.WindowState = FormWindowState.Maximized;

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();

            this.tablaPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();

            this.ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label tituloLabel;
        private Label descripcionLabel;

        private Panel contentPanel;
        private Panel tablaPanel;

        private DataGridView dataGridView1;
        private Button btnImportarProfes;
    }
}
