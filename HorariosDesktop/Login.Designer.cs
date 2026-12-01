using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelLogin = new System.Windows.Forms.Panel();
            this.badge = new System.Windows.Forms.Label();
            this.loginLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.usernameBox = new System.Windows.Forms.Panel();
            this.username = new System.Windows.Forms.TextBox();
            this.passLabel = new System.Windows.Forms.Label();
            this.passwordBox = new System.Windows.Forms.Panel();
            this.password = new System.Windows.Forms.TextBox();
            this.loginBtn = new System.Windows.Forms.Button();
            this.responseTxt = new System.Windows.Forms.Label();
            this.footerLabel = new System.Windows.Forms.Label();
            this.panelLogin.SuspendLayout();
            this.usernameBox.SuspendLayout();
            this.passwordBox.SuspendLayout();
            this.SuspendLayout();
            //
            // panelLogin (lienzo de la tarjeta: sombra + tarjeta se dibujan en PintarTarjeta)
            //
            this.panelLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelLogin.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.panelLogin.Controls.Add(this.badge);
            this.panelLogin.Controls.Add(this.loginLabel);
            this.panelLogin.Controls.Add(this.subtitleLabel);
            this.panelLogin.Controls.Add(this.userLabel);
            this.panelLogin.Controls.Add(this.usernameBox);
            this.panelLogin.Controls.Add(this.passLabel);
            this.panelLogin.Controls.Add(this.passwordBox);
            this.panelLogin.Controls.Add(this.loginBtn);
            this.panelLogin.Controls.Add(this.responseTxt);
            this.panelLogin.Controls.Add(this.footerLabel);
            this.panelLogin.Location = new System.Drawing.Point(198, 38);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(404, 444);
            this.panelLogin.TabIndex = 0;
            this.panelLogin.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarTarjeta);
            this.panelLogin.Paint += new System.Windows.Forms.PaintEventHandler(this.panelLogin_Paint);
            //
            // badge (logo MZ)
            //
            this.badge.BackColor = System.Drawing.Color.White;
            this.badge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.badge.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            this.badge.Location = new System.Drawing.Point(36, 32);
            this.badge.Name = "badge";
            this.badge.Size = new System.Drawing.Size(40, 40);
            this.badge.TabIndex = 9;
            this.badge.Text = "MZ";
            this.badge.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarBadge);
            //
            // loginLabel (título)
            //
            this.loginLabel.AutoSize = true;
            this.loginLabel.BackColor = System.Drawing.Color.Transparent;
            this.loginLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.loginLabel.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.loginLabel.Location = new System.Drawing.Point(34, 82);
            this.loginLabel.Name = "loginLabel";
            this.loginLabel.Size = new System.Drawing.Size(150, 31);
            this.loginLabel.TabIndex = 0;
            this.loginLabel.Text = "Inicia sesión";
            //
            // subtitleLabel (descripción)
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            this.subtitleLabel.Location = new System.Drawing.Point(36, 116);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(290, 15);
            this.subtitleLabel.TabIndex = 8;
            this.subtitleLabel.Text = "Introduce tus credenciales para acceder a tu cuenta.";
            //
            // userLabel
            //
            this.userLabel.AutoSize = true;
            this.userLabel.BackColor = System.Drawing.Color.Transparent;
            this.userLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.userLabel.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.userLabel.Location = new System.Drawing.Point(36, 156);
            this.userLabel.Name = "userLabel";
            this.userLabel.Size = new System.Drawing.Size(100, 15);
            this.userLabel.TabIndex = 7;
            this.userLabel.Text = "Usuario o email";
            //
            // usernameBox (campo con borde redondeado, se dibuja en PintarCampo)
            //
            this.usernameBox.BackColor = System.Drawing.Color.White;
            this.usernameBox.Controls.Add(this.username);
            this.usernameBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.usernameBox.Location = new System.Drawing.Point(36, 178);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Size = new System.Drawing.Size(330, 40);
            this.usernameBox.TabIndex = 1;
            this.usernameBox.Click += new System.EventHandler(this.Caja_Click);
            this.usernameBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarCampo);
            //
            // username
            //
            this.username.BackColor = System.Drawing.Color.White;
            this.username.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.username.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.username.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.username.Location = new System.Drawing.Point(13, 10);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(304, 19);
            this.username.TabIndex = 1;
            this.username.Enter += new System.EventHandler(this.Campo_Enter);
            this.username.Leave += new System.EventHandler(this.Campo_Leave);
            //
            // passLabel
            //
            this.passLabel.AutoSize = true;
            this.passLabel.BackColor = System.Drawing.Color.Transparent;
            this.passLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.passLabel.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.passLabel.Location = new System.Drawing.Point(36, 230);
            this.passLabel.Name = "passLabel";
            this.passLabel.Size = new System.Drawing.Size(75, 15);
            this.passLabel.TabIndex = 6;
            this.passLabel.Text = "Contraseña";
            //
            // passwordBox (campo con borde redondeado, se dibuja en PintarCampo)
            //
            this.passwordBox.BackColor = System.Drawing.Color.White;
            this.passwordBox.Controls.Add(this.password);
            this.passwordBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passwordBox.Location = new System.Drawing.Point(36, 252);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.Size = new System.Drawing.Size(330, 40);
            this.passwordBox.TabIndex = 2;
            this.passwordBox.Click += new System.EventHandler(this.Caja_Click);
            this.passwordBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PintarCampo);
            //
            // password
            //
            this.password.BackColor = System.Drawing.Color.White;
            this.password.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.password.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.password.ForeColor = System.Drawing.Color.FromArgb(9, 9, 11);
            this.password.Location = new System.Drawing.Point(13, 10);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(304, 19);
            this.password.TabIndex = 2;
            this.password.UseSystemPasswordChar = true;
            this.password.Enter += new System.EventHandler(this.Campo_Enter);
            this.password.Leave += new System.EventHandler(this.Campo_Leave);
            //
            // loginBtn (botón primario negro, se dibuja en Boton_Pintar)
            //
            this.loginBtn.BackColor = System.Drawing.Color.White;
            this.loginBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginBtn.FlatAppearance.BorderSize = 0;
            this.loginBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.loginBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.loginBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.loginBtn.ForeColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.loginBtn.Location = new System.Drawing.Point(36, 316);
            this.loginBtn.Name = "loginBtn";
            this.loginBtn.Size = new System.Drawing.Size(330, 40);
            this.loginBtn.TabIndex = 3;
            this.loginBtn.Text = "Iniciar sesión";
            this.loginBtn.UseVisualStyleBackColor = false;
            this.loginBtn.Click += new System.EventHandler(this.loginBtn_Click);
            this.loginBtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Boton_Down);
            this.loginBtn.MouseEnter += new System.EventHandler(this.Boton_Enter);
            this.loginBtn.MouseLeave += new System.EventHandler(this.Boton_Leave);
            this.loginBtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Boton_Up);
            this.loginBtn.Paint += new System.Windows.Forms.PaintEventHandler(this.Boton_Pintar);
            //
            // responseTxt (mensajes de error)
            //
            this.responseTxt.BackColor = System.Drawing.Color.Transparent;
            this.responseTxt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.responseTxt.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.responseTxt.Location = new System.Drawing.Point(36, 364);
            this.responseTxt.Name = "responseTxt";
            this.responseTxt.Size = new System.Drawing.Size(330, 20);
            this.responseTxt.TabIndex = 4;
            this.responseTxt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Login
            //
            this.AcceptButton = this.loginBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.panelLogin);
            this.DoubleBuffered = true;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();
            this.usernameBox.ResumeLayout(false);
            this.usernameBox.PerformLayout();
            this.passwordBox.ResumeLayout(false);
            this.passwordBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // ------------------------------------------------------------------
        // Estilo shadcn: dibujo suavizado (antialias) sin clases nuevas
        // ------------------------------------------------------------------

        private bool _btnHover;
        private bool _btnDown;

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

        // Sombra suave + tarjeta blanca con borde zinc-200
        private void PintarTarjeta(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var card = new Rectangle(12, 8, 379, 419);

            for (int i = 0; i < 8; i++)
            {
                var sombra = new Rectangle(card.X - i, card.Y + 4 - i, card.Width + 2 * i, card.Height + 2 * i);
                using (var p = RectRedondeado(sombra, 12 + i))
                using (var b = new SolidBrush(Color.FromArgb(5, 0, 0, 0)))
                    g.FillPath(b, p);
            }

            using (var path = RectRedondeado(card, 12))
            {
                g.FillPath(Brushes.White, path);
                using (var pen = new Pen(Color.FromArgb(228, 228, 231), 1f))
                    g.DrawPath(pen, path);
            }
        }

        // Logo MZ redondeado
        private void PintarBadge(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            var r = new Rectangle(0, 0, badge.Width - 1, badge.Height - 1);
            using (var path = RectRedondeado(r, 10))
            using (var b = new SolidBrush(Color.FromArgb(255, 205, 0)))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, badge.Text, badge.Font, r, badge.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        // Campo de texto: borde redondeado; con foco, borde oscuro + anillo suave
        private void PintarCampo(object sender, PaintEventArgs e)
        {
            var box = (Control)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            bool foco = box.Tag is bool && (bool)box.Tag;

            if (foco)
            {
                var anillo = new Rectangle(1, 1, box.Width - 3, box.Height - 3);
                using (var path = RectRedondeado(anillo, 7))
                using (var pen = new Pen(Color.FromArgb(212, 212, 216), 3f))
                    g.DrawPath(pen, path);
            }

            var r = new Rectangle(2, 2, box.Width - 5, box.Height - 5);
            using (var path = RectRedondeado(r, 6))
            using (var pen = new Pen(foco ? Color.FromArgb(24, 24, 27) : Color.FromArgb(228, 228, 231), 1f))
                g.DrawPath(pen, path);
        }

        private void Campo_Enter(object sender, System.EventArgs e)
        {
            var parent = ((Control)sender).Parent;
            parent.Tag = true;
            parent.Invalidate();
        }

        private void Campo_Leave(object sender, System.EventArgs e)
        {
            var parent = ((Control)sender).Parent;
            parent.Tag = false;
            parent.Invalidate();
        }

        private void Caja_Click(object sender, System.EventArgs e)
        {
            var box = (Control)sender;
            if (box.Controls.Count > 0) box.Controls[0].Focus();
        }

        // Botón primario: negro, hover más claro, pulsado aún más claro
        private void Boton_Pintar(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Color fondo = !loginBtn.Enabled ? Color.FromArgb(161, 161, 170)
                        : _btnDown ? Color.FromArgb(63, 63, 70)
                        : _btnHover ? Color.FromArgb(39, 39, 42)
                        : Color.FromArgb(24, 24, 27);

            var r = new Rectangle(0, 0, loginBtn.Width - 1, loginBtn.Height - 1);
            using (var path = RectRedondeado(r, 8))
            using (var b = new SolidBrush(fondo))
                g.FillPath(b, path);

            TextRenderer.DrawText(g, loginBtn.Text, loginBtn.Font, r, loginBtn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void Boton_Enter(object sender, System.EventArgs e) { _btnHover = true; loginBtn.Invalidate(); }
        private void Boton_Leave(object sender, System.EventArgs e) { _btnHover = false; _btnDown = false; loginBtn.Invalidate(); }
        private void Boton_Down(object sender, MouseEventArgs e) { _btnDown = true; loginBtn.Invalidate(); }
        private void Boton_Up(object sender, MouseEventArgs e) { _btnDown = false; loginBtn.Invalidate(); }

        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label badge;
        private System.Windows.Forms.Panel usernameBox;
        private System.Windows.Forms.Panel passwordBox;
        private System.Windows.Forms.Button loginBtn;
        private System.Windows.Forms.Label loginLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label userLabel;
        private System.Windows.Forms.Label passLabel;
        private System.Windows.Forms.Label footerLabel;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.Label responseTxt;
    }
}