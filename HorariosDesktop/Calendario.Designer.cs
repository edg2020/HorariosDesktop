using System.Drawing;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class Calendario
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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.calTitulo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.anteriorBtn = new System.Windows.Forms.Button();
            this.anioLbl = new System.Windows.Forms.Label();
            this.siguienteBtn = new System.Windows.Forms.Button();
            this.hoyBtn = new System.Windows.Forms.Button();
            this.actionBar = new System.Windows.Forms.Panel();
            this.resumenLbl = new System.Windows.Forms.Label();
            this.limpiarBtn = new System.Windows.Forms.Button();
            this.desbloquearBtn = new System.Windows.Forms.Button();
            this.bloquearBtn = new System.Windows.Forms.Button();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.lienzo = new System.Windows.Forms.PictureBox();
            this.headerPanel.SuspendLayout();
            this.actionBar.SuspendLayout();
            this.contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lienzo)).BeginInit();
            this.SuspendLayout();
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.headerPanel.Controls.Add(this.calTitulo);
            this.headerPanel.Controls.Add(this.label1);
            this.headerPanel.Controls.Add(this.anteriorBtn);
            this.headerPanel.Controls.Add(this.anioLbl);
            this.headerPanel.Controls.Add(this.siguienteBtn);
            this.headerPanel.Controls.Add(this.hoyBtn);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1000, 92);
            //
            // calTitulo
            //
            this.calTitulo.AutoSize = true;
            this.calTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.calTitulo.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.calTitulo.Location = new System.Drawing.Point(22, 14);
            this.calTitulo.Name = "calTitulo";
            this.calTitulo.Text = "Calendario";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.label1.Location = new System.Drawing.Point(25, 58);
            this.label1.Name = "label1";
            this.label1.Text = "Arrastra o usa Shift + clic para seleccionar varios días.";
            //
            // anteriorBtn
            //
            this.anteriorBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.anteriorBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.anteriorBtn.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.anteriorBtn.Location = new System.Drawing.Point(710, 28);
            this.anteriorBtn.Name = "anteriorBtn";
            this.anteriorBtn.Size = new System.Drawing.Size(36, 36);
            this.anteriorBtn.Text = "‹";
            this.anteriorBtn.Click += new System.EventHandler(this.anteriorBtn_Click);
            this.anteriorBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Paint);
            //
            // anioLbl
            //
            this.anioLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.anioLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.anioLbl.Location = new System.Drawing.Point(750, 28);
            this.anioLbl.Name = "anioLbl";
            this.anioLbl.Size = new System.Drawing.Size(80, 36);
            this.anioLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // siguienteBtn
            //
            this.siguienteBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.siguienteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.siguienteBtn.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.siguienteBtn.Location = new System.Drawing.Point(834, 28);
            this.siguienteBtn.Name = "siguienteBtn";
            this.siguienteBtn.Size = new System.Drawing.Size(36, 36);
            this.siguienteBtn.Text = "›";
            this.siguienteBtn.Click += new System.EventHandler(this.siguienteBtn_Click);
            this.siguienteBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Paint);
            //
            // hoyBtn
            //
            this.hoyBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.hoyBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hoyBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.hoyBtn.Location = new System.Drawing.Point(886, 28);
            this.hoyBtn.Name = "hoyBtn";
            this.hoyBtn.Size = new System.Drawing.Size(90, 36);
            this.hoyBtn.Text = "Hoy";
            this.hoyBtn.Click += new System.EventHandler(this.hoyBtn_Click);
            this.hoyBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Paint);
            //
            // actionBar
            //
            this.actionBar.BackColor = System.Drawing.Color.White;
            this.actionBar.Controls.Add(this.resumenLbl);
            this.actionBar.Controls.Add(this.limpiarBtn);
            this.actionBar.Controls.Add(this.desbloquearBtn);
            this.actionBar.Controls.Add(this.bloquearBtn);
            this.actionBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.actionBar.Name = "actionBar";
            this.actionBar.Size = new System.Drawing.Size(1000, 72);
            this.actionBar.Paint += new System.Windows.Forms.PaintEventHandler(this.actionBar_Paint);
            //
            // resumenLbl
            //
            this.resumenLbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.resumenLbl.AutoEllipsis = true;
            this.resumenLbl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.resumenLbl.Location = new System.Drawing.Point(24, 16);
            this.resumenLbl.Name = "resumenLbl";
            this.resumenLbl.Size = new System.Drawing.Size(500, 40);
            this.resumenLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // limpiarBtn
            //
            this.limpiarBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.limpiarBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.limpiarBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.limpiarBtn.Location = new System.Drawing.Point(540, 16);
            this.limpiarBtn.Name = "limpiarBtn";
            this.limpiarBtn.Size = new System.Drawing.Size(108, 40);
            this.limpiarBtn.Text = "Limpiar";
            this.limpiarBtn.Click += new System.EventHandler(this.limpiarBtn_Click);
            this.limpiarBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Paint);
            //
            // desbloquearBtn
            //
            this.desbloquearBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.desbloquearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.desbloquearBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.desbloquearBtn.Location = new System.Drawing.Point(656, 16);
            this.desbloquearBtn.Name = "desbloquearBtn";
            this.desbloquearBtn.Size = new System.Drawing.Size(156, 40);
            this.desbloquearBtn.Text = "Desbloquear";
            this.desbloquearBtn.Click += new System.EventHandler(this.desbloquearBtn_Click);
            this.desbloquearBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Paint);
            //
            // bloquearBtn
            //
            this.bloquearBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bloquearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bloquearBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.bloquearBtn.Location = new System.Drawing.Point(820, 16);
            this.bloquearBtn.Name = "bloquearBtn";
            this.bloquearBtn.Size = new System.Drawing.Size(156, 40);
            this.bloquearBtn.Text = "Bloquear";
            this.bloquearBtn.Click += new System.EventHandler(this.bloquearBtn_Click);
            this.bloquearBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Paint);
            //
            // contentPanel
            //
            this.contentPanel.AutoScroll = true;
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.contentPanel.Controls.Add(this.lienzo);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1000, 436);
            this.contentPanel.Resize += new System.EventHandler(this.contentPanel_Resize);
            //
            // lienzo
            //
            this.lienzo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lienzo.Location = new System.Drawing.Point(0, 0);
            this.lienzo.Name = "lienzo";
            this.lienzo.Size = new System.Drawing.Size(980, 436);
            this.lienzo.TabStop = false;
            this.lienzo.Paint += new System.Windows.Forms.PaintEventHandler(this.lienzo_Paint);
            this.lienzo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lienzo_MouseDown);
            this.lienzo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lienzo_MouseMove);
            //
            // Calendario
            //
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.actionBar);
            this.Controls.Add(this.headerPanel);
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "Calendario";
            this.Text = "Calendario";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Calendario_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.actionBar.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lienzo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label calTitulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button anteriorBtn;
        private System.Windows.Forms.Label anioLbl;
        private System.Windows.Forms.Button siguienteBtn;
        private System.Windows.Forms.Button hoyBtn;
        private System.Windows.Forms.Panel actionBar;
        private System.Windows.Forms.Label resumenLbl;
        private System.Windows.Forms.Button limpiarBtn;
        private System.Windows.Forms.Button desbloquearBtn;
        private System.Windows.Forms.Button bloquearBtn;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.PictureBox lienzo;
    }
}