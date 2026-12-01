using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class Calendario
    {
        private System.ComponentModel.IContainer components = null;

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
            this.label1 = new System.Windows.Forms.Label();
            this.diaCalendario = new System.Windows.Forms.MonthCalendar();
            this.bloquearBtn = new System.Windows.Forms.Button();
            this.desbloquearBtn = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.calTitulo = new System.Windows.Forms.Label();
            this.actionBar = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            this.actionBar.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // headerPanel (título y descripción)
            //
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.headerPanel.Controls.Add(this.calTitulo);
            this.headerPanel.Controls.Add(this.label1);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1000, 92);
            this.headerPanel.TabIndex = 3;
            //
            // calTitulo
            //
            this.calTitulo.AutoSize = true;
            this.calTitulo.BackColor = System.Drawing.Color.Transparent;
            this.calTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.calTitulo.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.calTitulo.Location = new System.Drawing.Point(22, 16);
            this.calTitulo.Name = "calTitulo";
            this.calTitulo.Size = new System.Drawing.Size(140, 37);
            this.calTitulo.TabIndex = 1;
            this.calTitulo.Text = "Calendario";
            //
            // label1 (descripción; tu código puede cambiar su texto)
            //
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.label1.Location = new System.Drawing.Point(25, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(380, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selecciona uno o varios días y pulsa Bloquear o Desbloquear.";
            //
            // actionBar (barra inferior con las acciones)
            //
            this.actionBar.BackColor = System.Drawing.Color.White;
            this.actionBar.Controls.Add(this.desbloquearBtn);
            this.actionBar.Controls.Add(this.bloquearBtn);
            this.actionBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.actionBar.Location = new System.Drawing.Point(0, 528);
            this.actionBar.Name = "actionBar";
            this.actionBar.Size = new System.Drawing.Size(1000, 72);
            this.actionBar.TabIndex = 2;
            this.actionBar.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarAccion);
            //
            // desbloquearBtn (secundario: contorno)
            //
            this.desbloquearBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.desbloquearBtn.BackColor = System.Drawing.Color.White;
            this.desbloquearBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.desbloquearBtn.FlatAppearance.BorderSize = 0;
            this.desbloquearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.desbloquearBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.desbloquearBtn.Location = new System.Drawing.Point(658, 16);
            this.desbloquearBtn.Name = "desbloquearBtn";
            this.desbloquearBtn.Size = new System.Drawing.Size(156, 40);
            this.desbloquearBtn.TabIndex = 1;
            this.desbloquearBtn.Text = "Desbloquear";
            this.desbloquearBtn.UseVisualStyleBackColor = false;
            this.desbloquearBtn.Click += new System.EventHandler(this.desbloquearBtn_Click);
            this.desbloquearBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BotonCal_Down);
            this.desbloquearBtn.MouseEnter += new System.EventHandler(this.BotonCal_Enter);
            this.desbloquearBtn.MouseLeave += new System.EventHandler(this.BotonCal_Leave);
            this.desbloquearBtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BotonCal_Up);
            this.desbloquearBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.BotonCal_Pintar);
            //
            // bloquearBtn (primario: negro)
            //
            this.bloquearBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bloquearBtn.BackColor = System.Drawing.Color.White;
            this.bloquearBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bloquearBtn.FlatAppearance.BorderSize = 0;
            this.bloquearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bloquearBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.bloquearBtn.ForeColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.bloquearBtn.Location = new System.Drawing.Point(822, 16);
            this.bloquearBtn.Name = "bloquearBtn";
            this.bloquearBtn.Size = new System.Drawing.Size(156, 40);
            this.bloquearBtn.TabIndex = 2;
            this.bloquearBtn.Text = "Bloquear";
            this.bloquearBtn.UseVisualStyleBackColor = false;
            this.bloquearBtn.Click += new System.EventHandler(this.bloquearBtn_Click);
            this.bloquearBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BotonCal_Down);
            this.bloquearBtn.MouseEnter += new System.EventHandler(this.BotonCal_Enter);
            this.bloquearBtn.MouseLeave += new System.EventHandler(this.BotonCal_Leave);
            this.bloquearBtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BotonCal_Up);
            this.bloquearBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.BotonCal_Pintar);
            //
            // contentPanel (zona central con scroll para el calendario)
            //
            this.contentPanel.AutoScroll = true;
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.contentPanel.Controls.Add(this.diaCalendario);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 92);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1000, 436);
            this.contentPanel.TabIndex = 0;
            //
            // diaCalendario
            //
            this.diaCalendario.BackColor = System.Drawing.Color.White;
            this.diaCalendario.CalendarDimensions = new System.Drawing.Size(5, 3);
            this.diaCalendario.FirstDayOfWeek = System.Windows.Forms.Day.Monday;
            this.diaCalendario.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.diaCalendario.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.diaCalendario.Location = new System.Drawing.Point(24, 8);
            this.diaCalendario.MaxSelectionCount = 366;
            this.diaCalendario.Name = "diaCalendario";
            this.diaCalendario.ShowToday = false;
            this.diaCalendario.TabIndex = 0;
            this.diaCalendario.TitleBackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.diaCalendario.TitleForeColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.diaCalendario.TrailingForeColor = System.Drawing.Color.FromArgb(212, 212, 216);
            //
            // Calendario
            //
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.actionBar);
            this.Controls.Add(this.headerPanel);
            this.DoubleBuffered = true;
            this.Name = "Calendario";
            this.Text = "Calendario";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Calendario_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.actionBar.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ------------------------------------------------------------------
        // Estilo shadcn: dibujo suavizado (sin clases nuevas)
        // ------------------------------------------------------------------

        private Button _botonHover;
        private Button _botonPulsado;

        private static GraphicsPath RectRedondeado(Rectangle r, int radio)
        {
            int d = radio * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Línea fina superior de la barra de acciones
        private void PintarAccion(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(228, 228, 231), 1f))
                e.Graphics.DrawLine(pen, 0, 0, actionBar.Width, 0);
        }

        // Bloquear = botón primario negro; Desbloquear = botón de contorno
        private void BotonCal_Pintar(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            bool primario = btn == bloquearBtn;
            bool hover = btn == _botonHover;
            bool pulsado = btn == _botonPulsado;
            var r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);

            Color fondo, texto;
            if (primario)
            {
                fondo = pulsado ? Color.FromArgb(63, 63, 70)
                      : hover ? Color.FromArgb(39, 39, 42)
                      : Color.FromArgb(24, 24, 27);
                texto = Color.FromArgb(250, 250, 250);
            }
            else
            {
                fondo = (pulsado || hover) ? Color.FromArgb(244, 244, 245) : Color.White;
                texto = Color.FromArgb(24, 24, 27);
            }

            using (var path = RectRedondeado(r, 8))
            {
                using (var b = new SolidBrush(fondo))
                    g.FillPath(b, path);
                if (!primario)
                    using (var pen = new Pen(Color.FromArgb(228, 228, 231), 1f))
                        g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(g, btn.Text, btn.Font, r, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void BotonCal_Enter(object sender, System.EventArgs e) { _botonHover = (Button)sender; _botonHover.Invalidate(); }
        private void BotonCal_Leave(object sender, System.EventArgs e)
        {
            var b = (Button)sender;
            if (_botonHover == b) _botonHover = null;
            if (_botonPulsado == b) _botonPulsado = null;
            b.Invalidate();
        }
        private void BotonCal_Down(object sender, MouseEventArgs e) { _botonPulsado = (Button)sender; _botonPulsado.Invalidate(); }
        private void BotonCal_Up(object sender, MouseEventArgs e)
        {
            var b = (Button)sender;
            if (_botonPulsado == b) _botonPulsado = null;
            b.Invalidate();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MonthCalendar diaCalendario;
        private System.Windows.Forms.Button bloquearBtn;
        private System.Windows.Forms.Button desbloquearBtn;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label calTitulo;
        private System.Windows.Forms.Panel actionBar;
        private System.Windows.Forms.Panel contentPanel;
    }
}