
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HorariosDesktop
{
    partial class Inicio
    {
        private System.ComponentModel.IContainer components = null;

        private Panel headerPanel;
        private Label tituloLabel;
        private Panel contentPanel;
        private TableLayoutPanel tarjetasPanel;

        private Panel nombramientosPanel;
        private Panel solicitudesPanel;
        private Panel cursosPanel;
        private Panel profesoresPanel;

        private Label nombramientosTitulo;
        private Label solicitudesTitulo;
        private Label cursosTitulo;
        private Label profesoresTitulo;

        private Label nombramientosNumero;
        private Label solicitudesNumero;
        private Label cursosNumero;
        private Label profesoresNumero;

        private Label nombramientosIcono;
        private Label solicitudesIcono;
        private Label cursosIcono;
        private Label profesoresIcono;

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

            this.contentPanel = new Panel();
            this.tarjetasPanel = new TableLayoutPanel();

            // Crear tarjetas
            this.nombramientosPanel = CrearTarjeta(
                "Nombramientos", "0", "01",
                out nombramientosTitulo,
                out nombramientosNumero,
                out nombramientosIcono);

            this.solicitudesPanel = CrearTarjeta(
                "Solicitudes", "0", "02",
                out solicitudesTitulo,
                out solicitudesNumero,
                out solicitudesIcono);

            this.cursosPanel = CrearTarjeta(
                "Cursos", "0", "03",
                out cursosTitulo,
                out cursosNumero,
                out cursosIcono);

            this.profesoresPanel = CrearTarjeta(
                "Profesores", "0", "04",
                out profesoresTitulo,
                out profesoresNumero,
                out profesoresIcono);

            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.tarjetasPanel.SuspendLayout();
            this.SuspendLayout();

            // HEADER PANEL
            this.headerPanel.BackColor = Color.FromArgb(250, 250, 250);
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Height = 100;

            this.headerPanel.Controls.Add(this.tituloLabel);

            // TITULO
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.Font =
                new Font("Segoe UI Semibold", 20F);

            this.tituloLabel.ForeColor =
                Color.FromArgb(9, 9, 11);

            this.tituloLabel.Location = new Point(24, 17);
            this.tituloLabel.Text = "Inicio";

            // CONTENT PANEL
            this.contentPanel.BackColor =
                Color.FromArgb(250, 250, 250);

            this.contentPanel.Dock = DockStyle.Fill;

            this.contentPanel.Padding =
                new Padding(24, 10, 24, 24);

            this.contentPanel.Controls.Add(this.tarjetasPanel);

            // TARJETAS PANEL
            this.tarjetasPanel.Dock = DockStyle.Fill;

            this.tarjetasPanel.BackColor =
                Color.FromArgb(250, 250, 250);

            this.tarjetasPanel.ColumnCount = 2;
            this.tarjetasPanel.RowCount = 2;

            this.tarjetasPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tarjetasPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            this.tarjetasPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            this.tarjetasPanel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            this.tarjetasPanel.Padding = new Padding(0);

            // ESPACIADO ENTRE TARJETAS
            this.nombramientosPanel.Margin =
                new Padding(0, 0, 10, 10);

            this.solicitudesPanel.Margin =
                new Padding(10, 0, 0, 10);

            this.cursosPanel.Margin =
                new Padding(0, 10, 10, 0);

            this.profesoresPanel.Margin =
                new Padding(10, 10, 0, 0);

            // AÑADIR TARJETAS
            this.tarjetasPanel.Controls.Add(
                this.nombramientosPanel, 0, 0);

            this.tarjetasPanel.Controls.Add(
                this.solicitudesPanel, 1, 0);

            this.tarjetasPanel.Controls.Add(
                this.cursosPanel, 0, 1);

            this.tarjetasPanel.Controls.Add(
                this.profesoresPanel, 1, 1);

            // FORMULARIO
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;

            this.BackColor = Color.FromArgb(250, 250, 250);

            this.ClientSize = new Size(1000, 600);

            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);

            this.DoubleBuffered = true;

            this.Name = "Inicio";
            this.Text = "Analíticas";

            this.WindowState = FormWindowState.Maximized;

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();

            this.tarjetasPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);

            this.ResumeLayout(false);
        }

        #endregion

        // MÉTODO PARA CREAR LAS TARJETAS
        private Panel CrearTarjeta(
            string titulo,
            string cantidad,
            string numero,
            out Label tituloLabel,
            out Label cantidadLabel,
            out Label iconoLabel)
        {
            Panel tarjeta = new Panel();

            tarjeta.BackColor = Color.White;
            tarjeta.Dock = DockStyle.Fill;
            tarjeta.BorderStyle = BorderStyle.FixedSingle;

            // NOMBRE
            tituloLabel = new Label();

            tituloLabel.AutoSize = true;
            tituloLabel.Font =
                new Font("Segoe UI Semibold", 11F);

            tituloLabel.ForeColor =
                Color.FromArgb(113, 113, 122);

            tituloLabel.Location = new Point(24, 25);
            tituloLabel.Text = titulo;

            // CANTIDAD
            cantidadLabel = new Label();

            cantidadLabel.AutoSize = true;
            cantidadLabel.Font =
                new Font("Segoe UI Semibold", 34F);

            cantidadLabel.ForeColor =
                Color.FromArgb(9, 9, 11);

            cantidadLabel.Location = new Point(21, 65);
            cantidadLabel.Text = cantidad;

            // IDENTIFICADOR
            iconoLabel = new Label();

            iconoLabel.AutoSize = true;
            iconoLabel.Font =
                new Font("Segoe UI Semibold", 10F);

            iconoLabel.ForeColor =
                Color.FromArgb(161, 161, 170);

            iconoLabel.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            iconoLabel.Location = new Point(300, 27);
            iconoLabel.Text = numero;

            tarjeta.Controls.Add(tituloLabel);
            tarjeta.Controls.Add(cantidadLabel);
            tarjeta.Controls.Add(iconoLabel);

            return tarjeta;
        }
    }
}
