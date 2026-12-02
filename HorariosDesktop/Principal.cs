using System;
using System.Drawing;
using System.Windows.Forms;

namespace HorariosDesktop
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Open Inicio and mark the correct button as active
            abrirFormulario(new Inicio(), inicioBtn);
        }

        private void abrirFormulario(Form formulario, Button boton)
        {
            // Close previous form
            foreach (Control control in panelContenido.Controls)
            {
                if (control is Form formAnterior)
                {
                    formAnterior.Close();
                    formAnterior.Dispose();
                }
            }

            panelContenido.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelContenido.Controls.Add(formulario);
            formulario.Show();

            // Activate the corresponding nav button (handled by Nav_Click + painting)
            if (boton != null)
            {
                Nav_Click(boton, EventArgs.Empty);
            }
        }

        // ---------- Navigation clicks ----------

        private void inicioBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new Inicio(), inicioBtn);
        }

        private void calendarioBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new Calendario(), calendarioBtn);
        }

        private void registroProfesBtn_Click_1(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroProfes(), registroProfesBtn);
        }

        private void registroSolicitudesBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroSolicitudes(), registroSolicitudesBtn);
        }

        private void registroCursosBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroCursos(), registroCursosBtn);
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "¿Estás seguro de que deseas cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Hide();
                new Login().Show();
                this.Close();
            }
        }

        private void panelContenido_Paint(object sender, PaintEventArgs e) { }
    }
}