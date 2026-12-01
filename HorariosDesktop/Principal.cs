using System;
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
        }

        private void abrirFormulario(Form formulario)
        {
            foreach (Control control in panelContenido.Controls)
            {
                if (control is Form formularioAnterior)
                {
                    formularioAnterior.Close();
                    formularioAnterior.Dispose();
                }
            }

            panelContenido.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            panelContenido.Controls.Add(formulario);
            formulario.Show();
        }

        private void calendarioBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new Calendario());
        }

        private void registroProfesBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroUsuarios());
        }

        private void registroProfesBtn_Click_1(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroProfes());
        }

        private void registroSolicitudesBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroSolicitudes());
        }

        private void registroCursosBtn_Click(object sender, EventArgs e)
        {
            abrirFormulario(new RegistroCursos());
        }

        private void panelContenido_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
