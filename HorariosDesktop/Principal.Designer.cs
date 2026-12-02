
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class Principal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private Panel navbar;
        private Label badge;
        private Label brandLabel;
        private Label brandSubLabel;
        private Label menuLabel;

        private Button inicioBtn;
        private Button calendarioBtn;
        private Button registroProfesBtn;
        private Button registroSolicitudesBtn;
        private Button registroCursosBtn;
        private Button logoutBtn;

        private Panel panel1;
        private Panel panelContenido;

        private Button _navActivo;
        private Button _navHover;

        private void InitializeComponent()
        {
            this.navbar = new Panel();
            this.badge = new Label();
            this.brandLabel = new Label();
            this.brandSubLabel = new Label();
            this.menuLabel = new Label();

            this.inicioBtn = new Button();
            this.calendarioBtn = new Button();
            this.registroProfesBtn = new Button();
            this.registroSolicitudesBtn = new Button();
            this.registroCursosBtn = new Button();
            this.logoutBtn = new Button();

            this.panel1 = new Panel();
            this.panelContenido = new Panel();

            this.navbar.SuspendLayout();
            this.SuspendLayout();

            // NAVBAR
            this.navbar.BackColor = Color.White;
            this.navbar.Dock = DockStyle.Left;
            this.navbar.Name = "navbar";
            this.navbar.Size = new Size(220, 650);
            this.navbar.Paint += PintarNavbar;

            // BADGE
            this.badge.BackColor = Color.White;
            this.badge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.badge.ForeColor = Color.FromArgb(24, 24, 27);
            this.badge.Location = new Point(16, 14);
            this.badge.Size = new Size(36, 36);
            this.badge.Text = "MZ";
            this.badge.Paint += PintarBadge;

            // BRAND
            this.brandLabel.AutoSize = true;
            this.brandLabel.Font = new Font("Segoe UI Semibold", 10.5F);
            this.brandLabel.ForeColor = Color.FromArgb(9, 9, 11);
            this.brandLabel.Location = new Point(58, 14);
            this.brandLabel.Text = "Horarios";

            // SUBTITLE
            this.brandSubLabel.AutoSize = true;
            this.brandSubLabel.Font = new Font("Segoe UI", 8F);
            this.brandSubLabel.ForeColor = Color.FromArgb(113, 113, 122);
            this.brandSubLabel.Location = new Point(59, 34);
            this.brandSubLabel.Text = "Administración";

            // MENU
            this.menuLabel.AutoSize = true;
            this.menuLabel.Font = new Font("Segoe UI Semibold", 7.5F);
            this.menuLabel.ForeColor = Color.FromArgb(113, 113, 122);
            this.menuLabel.Location = new Point(20, 82);
            this.menuLabel.Text = "MENÚ";

            // BUTTONS
            ConfigureNavButton(inicioBtn, "inicioBtn", "Inicio", 100, 0);
            ConfigureNavButton(calendarioBtn, "calendarioBtn", "Calendario", 140, 1);
            ConfigureNavButton(registroProfesBtn, "registroProfesBtn", "Profesores", 180, 2);
            ConfigureNavButton(registroSolicitudesBtn, "registroSolicitudesBtn", "Solicitudes", 220, 3);
            ConfigureNavButton(registroCursosBtn, "registroCursosBtn", "Cursos", 260, 4);

            inicioBtn.Click += inicioBtn_Click;
            calendarioBtn.Click += calendarioBtn_Click;
            registroProfesBtn.Click += registroProfesBtn_Click_1;
            registroSolicitudesBtn.Click += registroSolicitudesBtn_Click;
            registroCursosBtn.Click += registroCursosBtn_Click;

            // PANEL1
            this.panel1.Name = "panel1";
            this.panel1.Visible = false;

            // LOGOUT
            this.logoutBtn.BackColor = Color.FromArgb(24, 24, 27);
            this.logoutBtn.Cursor = Cursors.Hand;
            this.logoutBtn.FlatStyle = FlatStyle.Flat;
            this.logoutBtn.FlatAppearance.BorderSize = 0;
            this.logoutBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 39, 42);
            this.logoutBtn.Font = new Font("Segoe UI Semibold", 9.5F);
            this.logoutBtn.ForeColor = Color.White;
            this.logoutBtn.Location = new Point(12, 590);
            this.logoutBtn.Size = new Size(196, 42);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Text = "↪   Cerrar sesión";
            this.logoutBtn.UseVisualStyleBackColor = false;
            this.logoutBtn.Click += logoutBtn_Click;
            this.logoutBtn.Paint += Logout_Pintar;

            // ADD CONTROLS TO NAVBAR
            this.navbar.Controls.Add(this.badge);
            this.navbar.Controls.Add(this.brandLabel);
            this.navbar.Controls.Add(this.brandSubLabel);
            this.navbar.Controls.Add(this.menuLabel);

            this.navbar.Controls.Add(this.inicioBtn);
            this.navbar.Controls.Add(this.calendarioBtn);
            this.navbar.Controls.Add(this.registroProfesBtn);
            this.navbar.Controls.Add(this.registroSolicitudesBtn);
            this.navbar.Controls.Add(this.registroCursosBtn);

            this.navbar.Controls.Add(this.panel1);
            this.navbar.Controls.Add(this.logoutBtn);

            // CONTENT PANEL
            this.panelContenido.BackColor = Color.FromArgb(250, 250, 250);
            this.panelContenido.Dock = DockStyle.Fill;
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Paint += panelContenido_Paint;

            // FORM
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(250, 250, 250);
            this.ClientSize = new Size(1100, 650);
            this.MinimumSize = new Size(900, 560);
            this.DoubleBuffered = true;
            this.Name = "Principal";
            this.Text = "Admin Horarios";

            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.navbar);

            this.Load += Form1_Load;

            this.navbar.ResumeLayout(false);
            this.navbar.PerformLayout();
            this.ResumeLayout(false);
        }

        // CONFIGURE BUTTONS
        private void ConfigureNavButton(
            Button btn,
            string name,
            string text,
            int y,
            int tabIndex)
        {
            btn.BackColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F);
            btn.Location = new Point(12, y);
            btn.Name = name;
            btn.Size = new Size(196, 36);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;

            btn.Click += Nav_Click;
            btn.MouseEnter += Nav_Enter;
            btn.MouseLeave += Nav_Leave;
            btn.Paint += Nav_Pintar;
        }

        // ROUNDED RECTANGLE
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

        // NAVBAR PAINT
        private void PintarNavbar(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(228, 228, 231), 1f))
            {
                e.Graphics.DrawLine(pen, navbar.Width - 1, 0,
                    navbar.Width - 1, navbar.Height);

                e.Graphics.DrawLine(pen, 0, 64, navbar.Width, 64);
            }
        }

        // BADGE PAINT
        private void PintarBadge(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            var r = new Rectangle(0, 0, badge.Width - 1, badge.Height - 1);

            using (var path = RectRedondeado(r, 8))
            using (var brush = new SolidBrush(Color.FromArgb(255, 205, 0)))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(g, badge.Text, badge.Font, r,
                badge.ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding);
        }

        // NAV BUTTON PAINT
        private void Nav_Pintar(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            bool activo = btn == _navActivo;
            bool hover = btn == _navHover;

            var r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);

            if (activo || hover)
            {
                using (var path = RectRedondeado(r, 6))
                using (var brush = new SolidBrush(
                    activo ? Color.FromArgb(244, 244, 245)
                           : Color.FromArgb(250, 250, 250)))
                {
                    g.FillPath(brush, path);
                }
            }

            using (var fuente = new Font(
                activo ? "Segoe UI Semibold" : "Segoe UI", 9.5F))
            {
                Color color = activo
                    ? Color.FromArgb(9, 9, 11)
                    : Color.FromArgb(82, 82, 91);

                var texto = new Rectangle(14, 0, btn.Width - 14, btn.Height);

                TextRenderer.DrawText(g, btn.Text, fuente, texto, color,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding);
            }
        }

        // NAV EVENTS
        private void Nav_Click(object sender, EventArgs e)
        {
            var anterior = _navActivo;
            _navActivo = (Button)sender;

            if (anterior != null)
                anterior.Invalidate();

            _navActivo.Invalidate();
        }

        private void Nav_Enter(object sender, EventArgs e)
        {
            _navHover = (Button)sender;
            _navHover.Invalidate();
        }

        private void Nav_Leave(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            if (_navHover == btn)
                _navHover = null;

            btn.Invalidate();
        }

        // LOGOUT PAINT
        private void Logout_Pintar(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(btn.BackColor);

            var r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);

            using (var path = RectRedondeado(r, 7))
            using (var brush = new SolidBrush(btn.BackColor))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(g, btn.Text, btn.Font, r,
                Color.White,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding);
        }
    }
}
