namespace HorariosDesktop.Componentes
{
    partial class ImportarProfesores
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnSeleccionar;
        private System.Windows.Forms.TextBox txtPreview;
        private System.Windows.Forms.Button btnImportar;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label tituloLabel;
        private System.Windows.Forms.Label descripcionLabel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel footerPanel;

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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.tituloLabel = new System.Windows.Forms.Label();
            this.descripcionLabel = new System.Windows.Forms.Label();
            this.btnSeleccionar = new System.Windows.Forms.Button();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.txtPreview = new System.Windows.Forms.TextBox();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.btnImportar = new System.Windows.Forms.Button();

            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();

            // ==================== FORM ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 440);
            this.MinimumSize = new System.Drawing.Size(520, 380);
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.headerPanel);
            this.Name = "ImportarProfesores";
            this.Text = "Importar Profesores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            // ==================== HEADER PANEL ====================
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 90;
            this.headerPanel.Controls.Add(this.tituloLabel);
            this.headerPanel.Controls.Add(this.descripcionLabel);
            this.headerPanel.Controls.Add(this.btnSeleccionar);

            // ==================== TITULO ====================
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.tituloLabel.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.tituloLabel.Location = new System.Drawing.Point(24, 14);
            this.tituloLabel.Text = "Importar Profesores";

            // ==================== DESCRIPCION ====================
            this.descripcionLabel.AutoSize = true;
            this.descripcionLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.descripcionLabel.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.descripcionLabel.Location = new System.Drawing.Point(24, 50);
            this.descripcionLabel.Text = "Selecciona un archivo XML con la lista de profesores para importarlo.";

            // ==================== BTN SELECCIONAR ====================
            this.btnSeleccionar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSeleccionar.BackColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.btnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeleccionar.FlatAppearance.BorderSize = 0;
            this.btnSeleccionar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnSeleccionar.ForeColor = System.Drawing.Color.White;
            this.btnSeleccionar.Location = new System.Drawing.Point(470, 30);
            this.btnSeleccionar.Size = new System.Drawing.Size(126, 34);
            this.btnSeleccionar.TabIndex = 0;
            this.btnSeleccionar.Text = "Seleccionar XML";
            this.btnSeleccionar.UseVisualStyleBackColor = false;
            this.btnSeleccionar.Click += new System.EventHandler(this.BtnSeleccionar_Click);

            // ==================== FOOTER PANEL ====================
            this.footerPanel.BackColor = System.Drawing.Color.White;
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Height = 56;
            this.footerPanel.Controls.Add(this.btnImportar);

            // ==================== BTN IMPORTAR ====================
            this.btnImportar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnImportar.BackColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.btnImportar.Enabled = false;
            this.btnImportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportar.FlatAppearance.BorderSize = 0;
            this.btnImportar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnImportar.ForeColor = System.Drawing.Color.White;
            this.btnImportar.Location = new System.Drawing.Point(24, 10);
            this.btnImportar.Size = new System.Drawing.Size(100, 34);
            this.btnImportar.TabIndex = 2;
            this.btnImportar.Text = "Importar";
            this.btnImportar.UseVisualStyleBackColor = false;
            this.btnImportar.Click += new System.EventHandler(this.BtnImportar_Click);

            // ==================== CONTENT PANEL ====================
            this.contentPanel.BackColor = System.Drawing.Color.White;
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.contentPanel.Controls.Add(this.txtPreview);

            // ==================== TXT PREVIEW ====================
            this.txtPreview.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtPreview.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.txtPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPreview.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtPreview.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.txtPreview.Location = new System.Drawing.Point(24, 12);
            this.txtPreview.Multiline = true;
            this.txtPreview.Name = "txtPreview";
            this.txtPreview.ReadOnly = true;
            this.txtPreview.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPreview.Size = new System.Drawing.Size(572, 276);
            this.txtPreview.TabIndex = 1;

            // ==================== RESUME ====================
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}