using System;
using System.Windows.Forms;

namespace HorariosDesktop.Componentes
{
    public partial class FormCrearCurso : Form
    {
        public FormCrearCurso()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // lógica de guardar
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}