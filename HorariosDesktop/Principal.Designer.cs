using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.navbar = new System.Windows.Forms.Panel();
            this.badge = new System.Windows.Forms.Label();
            this.brandLabel = new System.Windows.Forms.Label();
            this.brandSubLabel = new System.Windows.Forms.Label();
            this.menuLabel = new System.Windows.Forms.Label();
            this.registroCursosBtn = new System.Windows.Forms.Button();
            this.registroSolicitudesBtn = new System.Windows.Forms.Button();
            this.registroProfesBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.registroUsuariosBtn = new System.Windows.Forms.Button();
            this.calendarioBtn = new System.Windows.Forms.Button();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.logoutBtn = new System.Windows.Forms.Button();
            this.navbar.SuspendLayout();
            this.SuspendLayout();
            //
            // navbar (barra lateral: fondo blanco, borde derecho y separador en PintarNavbar)
            //
            this.navbar.BackColor = System.Drawing.Color.White;
            this.navbar.Controls.Add(this.badge);
            this.navbar.Controls.Add(this.brandLabel);
            this.navbar.Controls.Add(this.brandSubLabel);
            this.navbar.Controls.Add(this.menuLabel);
            this.navbar.Controls.Add(this.registroCursosBtn);
            this.navbar.Controls.Add(this.registroSolicitudesBtn);
            this.navbar.Controls.Add(this.registroProfesBtn);
            this.navbar.Controls.Add(this.panel1);
            this.navbar.Controls.Add(this.registroUsuariosBtn);
            this.navbar.Controls.Add(this.calendarioBtn);
            this.navbar.Controls.Add(this.logoutBtn);
            this.navbar.Dock = System.Windows.Forms.DockStyle.Left;
            this.navbar.Location = new System.Drawing.Point(0, 0);
            this.navbar.Name = "navbar";
            this.navbar.Size = new System.Drawing.Size(220, 650);
            this.navbar.TabIndex = 0;
            this.navbar.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarNavbar);
            //
            // badge (logo MZ)
            //
            this.badge.BackColor = System.Drawing.Color.White;
            this.badge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.badge.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.badge.Location = new System.Drawing.Point(16, 14);
            this.badge.Name = "badge";
            this.badge.Size = new System.Drawing.Size(36, 36);
            this.badge.TabIndex = 9;
            this.badge.Text = "MZ";
            this.badge.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarBadge);
            //
            // brandLabel
            //
            this.brandLabel.AutoSize = true;
            this.brandLabel.BackColor = System.Drawing.Color.Transparent;
            this.brandLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.brandLabel.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.brandLabel.Location = new System.Drawing.Point(58, 14);
            this.brandLabel.Name = "brandLabel";
            this.brandLabel.Size = new System.Drawing.Size(65, 19);
            this.brandLabel.TabIndex = 10;
            this.brandLabel.Text = "Horarios";
            //
            // brandSubLabel
            //
            this.brandSubLabel.AutoSize = true;
            this.brandSubLabel.BackColor = System.Drawing.Color.Transparent;
            this.brandSubLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.brandSubLabel.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.brandSubLabel.Location = new System.Drawing.Point(59, 34);
            this.brandSubLabel.Name = "brandSubLabel";
            this.brandSubLabel.Size = new System.Drawing.Size(60, 13);
            this.brandSubLabel.TabIndex = 11;
            this.brandSubLabel.Text = "Administración";
            //
            // menuLabel (título de sección)
            //
            this.menuLabel.AutoSize = true;
            this.menuLabel.BackColor = System.Drawing.Color.Transparent;
            this.menuLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F);
            this.menuLabel.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.menuLabel.Location = new System.Drawing.Point(20, 82);
            this.menuLabel.Name = "menuLabel";
            this.menuLabel.Size = new System.Drawing.Size(35, 13);
            this.menuLabel.TabIndex = 12;
            this.menuLabel.Text = "MENÚ";
            //
            // registroCursosBtn
            //
            this.registroCursosBtn.BackColor = System.Drawing.Color.White;
            this.registroCursosBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registroCursosBtn.FlatAppearance.BorderSize = 0;
            this.registroCursosBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registroCursosBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.registroCursosBtn.Location = new System.Drawing.Point(12, 260);
            this.registroCursosBtn.Name = "registroCursosBtn";
            this.registroCursosBtn.Size = new System.Drawing.Size(196, 36);
            this.registroCursosBtn.TabIndex = 4;
            this.registroCursosBtn.Text = "Cursos";
            this.registroCursosBtn.UseVisualStyleBackColor = false;
            this.registroCursosBtn.Click += new System.EventHandler(this.registroCursosBtn_Click);
            this.registroCursosBtn.Click += new System.EventHandler(this.Nav_Click);
            this.registroCursosBtn.MouseEnter += new System.EventHandler(this.Nav_Enter);
            this.registroCursosBtn.MouseLeave += new System.EventHandler(this.Nav_Leave);
            this.registroCursosBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Nav_Pintar);
            //
            // registroSolicitudesBtn
            //
            this.registroSolicitudesBtn.BackColor = System.Drawing.Color.White;
            this.registroSolicitudesBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registroSolicitudesBtn.FlatAppearance.BorderSize = 0;
            this.registroSolicitudesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registroSolicitudesBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.registroSolicitudesBtn.Location = new System.Drawing.Point(12, 220);
            this.registroSolicitudesBtn.Name = "registroSolicitudesBtn";
            this.registroSolicitudesBtn.Size = new System.Drawing.Size(196, 36);
            this.registroSolicitudesBtn.TabIndex = 3;
            this.registroSolicitudesBtn.Text = "Solicitudes";
            this.registroSolicitudesBtn.UseVisualStyleBackColor = false;
            this.registroSolicitudesBtn.Click += new System.EventHandler(this.registroSolicitudesBtn_Click);
            this.registroSolicitudesBtn.Click += new System.EventHandler(this.Nav_Click);
            this.registroSolicitudesBtn.MouseEnter += new System.EventHandler(this.Nav_Enter);
            this.registroSolicitudesBtn.MouseLeave += new System.EventHandler(this.Nav_Leave);
            this.registroSolicitudesBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Nav_Pintar);
            //
            // registroProfesBtn
            //
            this.registroProfesBtn.BackColor = System.Drawing.Color.White;
            this.registroProfesBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registroProfesBtn.FlatAppearance.BorderSize = 0;
            this.registroProfesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registroProfesBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.registroProfesBtn.Location = new System.Drawing.Point(12, 180);
            this.registroProfesBtn.Name = "registroProfesBtn";
            this.registroProfesBtn.Size = new System.Drawing.Size(196, 36);
            this.registroProfesBtn.TabIndex = 2;
            this.registroProfesBtn.Text = "Profesores";
            this.registroProfesBtn.UseVisualStyleBackColor = false;
            this.registroProfesBtn.Click += new System.EventHandler(this.registroProfesBtn_Click_1);
            this.registroProfesBtn.Click += new System.EventHandler(this.Nav_Click);
            this.registroProfesBtn.MouseEnter += new System.EventHandler(this.Nav_Enter);
            this.registroProfesBtn.MouseLeave += new System.EventHandler(this.Nav_Leave);
            this.registroProfesBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Nav_Pintar);
            //
            // panel1 (sin uso visual; se mantiene por compatibilidad con Form1.cs)
            //
            this.panel1.Location = new System.Drawing.Point(174, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(614, 426);
            this.panel1.TabIndex = 1;
            this.panel1.Visible = false;
            //
            // registroUsuariosBtn
            //
            this.registroUsuariosBtn.BackColor = System.Drawing.Color.White;
            this.registroUsuariosBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registroUsuariosBtn.FlatAppearance.BorderSize = 0;
            this.registroUsuariosBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registroUsuariosBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.registroUsuariosBtn.Location = new System.Drawing.Point(12, 140);
            this.registroUsuariosBtn.Name = "registroUsuariosBtn";
            this.registroUsuariosBtn.Size = new System.Drawing.Size(196, 36);
            this.registroUsuariosBtn.TabIndex = 1;
            this.registroUsuariosBtn.Text = "Usuarios";
            this.registroUsuariosBtn.UseVisualStyleBackColor = false;
            this.registroUsuariosBtn.Click += new System.EventHandler(this.registroProfesBtn_Click);
            this.registroUsuariosBtn.Click += new System.EventHandler(this.Nav_Click);
            this.registroUsuariosBtn.MouseEnter += new System.EventHandler(this.Nav_Enter);
            this.registroUsuariosBtn.MouseLeave += new System.EventHandler(this.Nav_Leave);
            this.registroUsuariosBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Nav_Pintar);
            //
            // calendarioBtn
            //
            this.calendarioBtn.BackColor = System.Drawing.Color.White;
            this.calendarioBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.calendarioBtn.FlatAppearance.BorderSize = 0;
            this.calendarioBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.calendarioBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.calendarioBtn.Location = new System.Drawing.Point(12, 100);
            this.calendarioBtn.Name = "calendarioBtn";
            this.calendarioBtn.Size = new System.Drawing.Size(196, 36);
            this.calendarioBtn.TabIndex = 0;
            this.calendarioBtn.Text = "Calendario";
            this.calendarioBtn.UseVisualStyleBackColor = false;
            this.calendarioBtn.Click += new System.EventHandler(this.calendarioBtn_Click);
            this.calendarioBtn.Click += new System.EventHandler(this.Nav_Click);
            this.calendarioBtn.MouseEnter += new System.EventHandler(this.Nav_Enter);
            this.calendarioBtn.MouseLeave += new System.EventHandler(this.Nav_Leave);
            this.calendarioBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Nav_Pintar);
            //
            // panelContenido (zona de contenido: ocupa todo el espacio restante)
            //
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(220, 0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(880, 650);
            this.panelContenido.TabIndex = 1;
            this.panelContenido.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContenido_Paint);
            //
            // Principal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.navbar);
            this.DoubleBuffered = true;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "Principal";
            this.Text = "Admin Horarios";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.navbar.ResumeLayout(false);
            this.navbar.PerformLayout();
            this.ResumeLayout(false);
            //
            // logoutBtn (cerrar sesión)
            //
            this.logoutBtn.BackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.logoutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutBtn.FlatAppearance.BorderSize = 0;
            this.logoutBtn.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(9, 9, 11);
            this.logoutBtn.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(39, 39, 42);
            this.logoutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutBtn.Font = new System.Drawing.Font(
                "Segoe UI Semibold", 9.5F);
            this.logoutBtn.ForeColor = System.Drawing.Color.White;
            this.logoutBtn.Location = new System.Drawing.Point(12, 590);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(196, 42);
            this.logoutBtn.TabIndex = 5;
            this.logoutBtn.Text = "   ↪   Cerrar sesión";
            this.logoutBtn.UseVisualStyleBackColor = false;
            this.logoutBtn.Click += new System.EventHandler(this.logoutBtn_Click);
            this.logoutBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Logout_Pintar);
        }

        #endregion

        // ------------------------------------------------------------------
        // Estilo shadcn: barra lateral con dibujo suavizado (sin clases nuevas)
        // ------------------------------------------------------------------

        private Button _navActivo;
        private Button _navHover;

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

        // Borde derecho de la barra y línea separadora bajo la cabecera
        private void PintarNavbar(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(228, 228, 231), 1f))
            {
                e.Graphics.DrawLine(pen, navbar.Width - 1, 0, navbar.Width - 1, navbar.Height);
                e.Graphics.DrawLine(pen, 0, 64, navbar.Width, 64);
            }
        }

        // Logo MZ redondeado
        private void PintarBadge(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            var r = new Rectangle(0, 0, badge.Width - 1, badge.Height - 1);
            using (var path = RectRedondeado(r, 8))
            using (var b = new SolidBrush(Color.FromArgb(255, 205, 0)))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, badge.Text, badge.Font, r, badge.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        // Botón de navegación: fondo zinc-100 si está activo o en hover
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
                using (var b = new SolidBrush(activo ? Color.FromArgb(244, 244, 245) : Color.FromArgb(250, 250, 250)))
                    g.FillPath(b, path);
            }

            var fuente = activo ? new Font("Segoe UI Semibold", 9.5F) : btn.Font;
            var color = activo ? Color.FromArgb(9, 9, 11) : Color.FromArgb(82, 82, 91);
            var texto = new Rectangle(14, 0, btn.Width - 14, btn.Height);
            TextRenderer.DrawText(g, btn.Text, fuente, texto, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            if (activo) fuente.Dispose();
        }

        private void Nav_Click(object sender, System.EventArgs e)
        {
            var anterior = _navActivo;
            _navActivo = (Button)sender;
            if (anterior != null) anterior.Invalidate();
            _navActivo.Invalidate();
        }

        private void Nav_Enter(object sender, System.EventArgs e)
        {
            _navHover = (Button)sender;
            _navHover.Invalidate();
        }

        private void Nav_Leave(object sender, System.EventArgs e)
        {
            var b = (Button)sender;
            if (_navHover == b) _navHover = null;
            b.Invalidate();
        }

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

            TextRenderer.DrawText(
                g,
                btn.Text,
                btn.Font,
                r,
                Color.White,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding
            );
        }

        private System.Windows.Forms.Panel navbar;
        private System.Windows.Forms.Label badge;
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Label brandSubLabel;
        private System.Windows.Forms.Label menuLabel;
        private System.Windows.Forms.Button registroUsuariosBtn;
        private System.Windows.Forms.Button calendarioBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Button registroCursosBtn;
        private System.Windows.Forms.Button registroSolicitudesBtn;
        private System.Windows.Forms.Button registroProfesBtn;
        private System.Windows.Forms.Button logoutBtn;
    }
}