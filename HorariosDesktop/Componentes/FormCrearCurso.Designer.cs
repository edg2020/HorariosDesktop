using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HorariosDesktop.Componentes
{
    partial class FormCrearCurso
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
            this.panelForm = new Panel();
            this.badge = new Label();
            this.tituloLabel = new Label();
            this.subtituloLabel = new Label();
            this.lblNombre = new Label();
            this.nombreBox = new Panel();
            this.txtNombre = new TextBox();
            this.lblFechaInicio = new Label();
            this.fechaInicioBox = new Panel();
            this.dtpFechaInicio = new DateTimePicker();
            this.lblFechaFin = new Label();
            this.fechaFinBox = new Panel();
            this.dtpFechaFin = new DateTimePicker();
            this.btnGuardar = new Button();
            this.btnCancelar = new Button();
            this.panelForm.SuspendLayout();
            this.nombreBox.SuspendLayout();
            this.fechaInicioBox.SuspendLayout();
            this.fechaFinBox.SuspendLayout();
            this.SuspendLayout();

            // panelForm
            this.panelForm.Anchor = AnchorStyles.None;
            this.panelForm.BackColor = Color.FromArgb(250, 250, 250);
            this.panelForm.Controls.Add(this.badge);
            this.panelForm.Controls.Add(this.tituloLabel);
            this.panelForm.Controls.Add(this.subtituloLabel);
            this.panelForm.Controls.Add(this.lblNombre);
            this.panelForm.Controls.Add(this.nombreBox);
            this.panelForm.Controls.Add(this.lblFechaInicio);
            this.panelForm.Controls.Add(this.fechaInicioBox);
            this.panelForm.Controls.Add(this.lblFechaFin);
            this.panelForm.Controls.Add(this.fechaFinBox);
            this.panelForm.Controls.Add(this.btnGuardar);
            this.panelForm.Controls.Add(this.btnCancelar);
            this.panelForm.Location = new Point(12, 8);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new Size(396, 380);
            this.panelForm.TabIndex = 0;
            this.panelForm.Paint += new PaintEventHandler(this.PintarTarjeta);

            // badge
            this.badge.BackColor = Color.White;
            this.badge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.badge.ForeColor = Color.FromArgb(24, 24, 27);
            this.badge.Location = new Point(32, 28);
            this.badge.Name = "badge";
            this.badge.Size = new Size(40, 40);
            this.badge.TabIndex = 9;
            this.badge.Text = "CR";
            this.badge.Paint += new PaintEventHandler(this.PintarBadge);

            // tituloLabel
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.BackColor = Color.Transparent;
            this.tituloLabel.Font = new Font("Segoe UI Semibold", 17F);
            this.tituloLabel.ForeColor = Color.FromArgb(9, 9, 11);
            this.tituloLabel.Location = new Point(30, 78);
            this.tituloLabel.Name = "tituloLabel";
            this.tituloLabel.Text = "Crear curso";

            // subtituloLabel
            this.subtituloLabel.AutoSize = true;
            this.subtituloLabel.BackColor = Color.Transparent;
            this.subtituloLabel.Font = new Font("Segoe UI", 9F);
            this.subtituloLabel.ForeColor = Color.FromArgb(113, 113, 122);
            this.subtituloLabel.Location = new Point(32, 112);
            this.subtituloLabel.Name = "subtituloLabel";
            this.subtituloLabel.Text = "Completa los datos para registrar un nuevo curso.";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = Color.Transparent;
            this.lblNombre.Font = new Font("Segoe UI Semibold", 9F);
            this.lblNombre.ForeColor = Color.FromArgb(9, 9, 11);
            this.lblNombre.Location = new Point(32, 148);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre del curso";

            // nombreBox
            this.nombreBox.BackColor = Color.White;
            this.nombreBox.Controls.Add(this.txtNombre);
            this.nombreBox.Cursor = Cursors.IBeam;
            this.nombreBox.Location = new Point(32, 170);
            this.nombreBox.Name = "nombreBox";
            this.nombreBox.Size = new Size(330, 40);
            this.nombreBox.TabIndex = 1;
            this.nombreBox.Click += new EventHandler(this.Caja_Click);
            this.nombreBox.Paint += new PaintEventHandler(this.PintarCampo);

            // txtNombre
            this.txtNombre.BackColor = Color.White;
            this.txtNombre.BorderStyle = BorderStyle.None;
            this.txtNombre.Font = new Font("Segoe UI", 10F);
            this.txtNombre.ForeColor = Color.FromArgb(9, 9, 11);
            this.txtNombre.Location = new Point(13, 10);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new Size(304, 18);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.Enter += new EventHandler(this.Campo_Enter);
            this.txtNombre.Leave += new EventHandler(this.Campo_Leave);

            // lblFechaInicio
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.BackColor = Color.Transparent;
            this.lblFechaInicio.Font = new Font("Segoe UI Semibold", 9F);
            this.lblFechaInicio.ForeColor = Color.FromArgb(9, 9, 11);
            this.lblFechaInicio.Location = new Point(32, 224);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Text = "Fecha de inicio";

            // fechaInicioBox
            this.fechaInicioBox.BackColor = Color.White;
            this.fechaInicioBox.Controls.Add(this.dtpFechaInicio);
            this.fechaInicioBox.Cursor = Cursors.IBeam;
            this.fechaInicioBox.Location = new Point(32, 246);
            this.fechaInicioBox.Name = "fechaInicioBox";
            this.fechaInicioBox.Size = new Size(160, 40);
            this.fechaInicioBox.TabIndex = 2;
            this.fechaInicioBox.Click += new EventHandler(this.Caja_Click);
            this.fechaInicioBox.Paint += new PaintEventHandler(this.PintarCampo);

            // dtpFechaInicio
            this.dtpFechaInicio.BackColor = Color.White;
            this.dtpFechaInicio.Font = new Font("Segoe UI", 10F);
            this.dtpFechaInicio.ForeColor = Color.FromArgb(9, 9, 11);
            this.dtpFechaInicio.Format = DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new Point(13, 10);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new Size(134, 18);
            this.dtpFechaInicio.TabIndex = 1;
            this.dtpFechaInicio.Enter += new EventHandler(this.Campo_Enter);
            this.dtpFechaInicio.Leave += new EventHandler(this.Campo_Leave);

            // lblFechaFin
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.BackColor = Color.Transparent;
            this.lblFechaFin.Font = new Font("Segoe UI Semibold", 9F);
            this.lblFechaFin.ForeColor = Color.FromArgb(9, 9, 11);
            this.lblFechaFin.Location = new Point(202, 224);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Text = "Fecha de fin";

            // fechaFinBox
            this.fechaFinBox.BackColor = Color.White;
            this.fechaFinBox.Controls.Add(this.dtpFechaFin);
            this.fechaFinBox.Cursor = Cursors.IBeam;
            this.fechaFinBox.Location = new Point(202, 246);
            this.fechaFinBox.Name = "fechaFinBox";
            this.fechaFinBox.Size = new Size(160, 40);
            this.fechaFinBox.TabIndex = 3;
            this.fechaFinBox.Click += new EventHandler(this.Caja_Click);
            this.fechaFinBox.Paint += new PaintEventHandler(this.PintarCampo);

            // dtpFechaFin
            this.dtpFechaFin.BackColor = Color.White;
            this.dtpFechaFin.Font = new Font("Segoe UI", 10F);
            this.dtpFechaFin.ForeColor = Color.FromArgb(9, 9, 11);
            this.dtpFechaFin.Format = DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new Point(13, 10);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new Size(134, 18);
            this.dtpFechaFin.TabIndex = 1;
            this.dtpFechaFin.Enter += new EventHandler(this.Campo_Enter);
            this.dtpFechaFin.Leave += new EventHandler(this.Campo_Leave);

            // btnGuardar
            this.btnGuardar.BackColor = Color.White;
            this.btnGuardar.Cursor = Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatAppearance.MouseDownBackColor = Color.White;
            this.btnGuardar.FlatAppearance.MouseOverBackColor = Color.White;
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.Font = new Font("Segoe UI Semibold", 9.5F);
            this.btnGuardar.ForeColor = Color.FromArgb(250, 250, 250);
            this.btnGuardar.Location = new Point(32, 306);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new Size(160, 40);
            this.btnGuardar.TabIndex = 4;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new EventHandler(this.btnGuardar_Click);
            this.btnGuardar.Paint += new PaintEventHandler(this.BotonPrimario_Pintar);
            this.btnGuardar.MouseDown += new MouseEventHandler(this.Boton_Down);
            this.btnGuardar.MouseEnter += new EventHandler(this.Boton_Enter);
            this.btnGuardar.MouseLeave += new EventHandler(this.Boton_Leave);
            this.btnGuardar.MouseUp += new MouseEventHandler(this.Boton_Up);

            // btnCancelar
            this.btnCancelar.BackColor = Color.White;
            this.btnCancelar.Cursor = Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatAppearance.MouseDownBackColor = Color.White;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = Color.White;
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.Font = new Font("Segoe UI Semibold", 9.5F);
            this.btnCancelar.ForeColor = Color.FromArgb(24, 24, 27);
            this.btnCancelar.Location = new Point(202, 306);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new Size(160, 40);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new EventHandler(this.btnCancelar_Click);
            this.btnCancelar.Paint += new PaintEventHandler(this.BotonSecundario_Pintar);
            this.btnCancelar.MouseDown += new MouseEventHandler(this.Boton_Down);
            this.btnCancelar.MouseEnter += new EventHandler(this.Boton_Enter);
            this.btnCancelar.MouseLeave += new EventHandler(this.Boton_Leave);
            this.btnCancelar.MouseUp += new MouseEventHandler(this.Boton_Up);

            // Form
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(250, 250, 250);
            this.ClientSize = new Size(420, 400);
            this.Controls.Add(this.panelForm);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormCrearCurso";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Crear Curso";

            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            this.nombreBox.ResumeLayout(false);
            this.nombreBox.PerformLayout();
            this.fechaInicioBox.ResumeLayout(false);
            this.fechaInicioBox.PerformLayout();
            this.fechaFinBox.ResumeLayout(false);
            this.fechaFinBox.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // ESTADO BOTONES
        private bool _btnHover;
        private bool _btnDown;

        // UTILIDADES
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

        private void PintarTarjeta(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var card = new Rectangle(0, 4, panelForm.Width - 1, panelForm.Height - 5);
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

        private void Campo_Enter(object sender, EventArgs e)
        {
            var parent = ((Control)sender).Parent;
            parent.Tag = true;
            parent.Invalidate();
        }

        private void Campo_Leave(object sender, EventArgs e)
        {
            var parent = ((Control)sender).Parent;
            parent.Tag = false;
            parent.Invalidate();
        }

        private void Caja_Click(object sender, EventArgs e)
        {
            var box = (Control)sender;
            if (box.Controls.Count > 0) box.Controls[0].Focus();
        }

        private void BotonPrimario_Pintar(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            Color fondo = !btn.Enabled ? Color.FromArgb(161, 161, 170)
                        : _btnDown ? Color.FromArgb(63, 63, 70)
                        : _btnHover ? Color.FromArgb(39, 39, 42)
                        : Color.FromArgb(24, 24, 27);
            var r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using (var path = RectRedondeado(r, 8))
            using (var b = new SolidBrush(fondo))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, btn.Text, btn.Font, r, btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void BotonSecundario_Pintar(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            Color fondo = _btnDown ? Color.FromArgb(244, 244, 245)
                        : _btnHover ? Color.FromArgb(250, 250, 250)
                        : Color.White;
            Color borde = _btnHover ? Color.FromArgb(161, 161, 170) : Color.FromArgb(228, 228, 231);
            var r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using (var path = RectRedondeado(r, 8))
            {
                using (var b = new SolidBrush(fondo))
                    g.FillPath(b, path);
                using (var pen = new Pen(borde, 1f))
                    g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, btn.Text, btn.Font, r, btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void Boton_Enter(object sender, EventArgs e) { _btnHover = true; ((Control)sender).Invalidate(); }
        private void Boton_Leave(object sender, EventArgs e) { _btnHover = false; _btnDown = false; ((Control)sender).Invalidate(); }
        private void Boton_Down(object sender, MouseEventArgs e) { _btnDown = true; ((Control)sender).Invalidate(); }
        private void Boton_Up(object sender, MouseEventArgs e) { _btnDown = false; ((Control)sender).Invalidate(); }

        // DECLARACIONES
        private Panel panelForm;
        private Label badge;
        private Label tituloLabel;
        private Label subtituloLabel;
        private Label lblNombre;
        private Panel nombreBox;
        private TextBox txtNombre;
        private Label lblFechaInicio;
        private Panel fechaInicioBox;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaFin;
        private Panel fechaFinBox;
        private DateTimePicker dtpFechaFin;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}