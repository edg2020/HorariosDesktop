using HorariosDesktop.Componentes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop
{
    public partial class RegistroCursos : Form
    {
        public RegistroCursos()
        {
            InitializeComponent();
            CargarCursos();
        }

        private async void CargarCursos()
        {
            try {
                var res = await ApiClient.Get("/api/admin/cursos");
                var datos = JsonSerializer.Deserialize<List<Curso>>(
                    res,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
                dataGridView1.DataSource = datos;
            } catch (Exception ex) {
                MessageBox.Show(
                    ex.Message,
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                 );
            }
        }

        private void btnNuevoCurso_Click(object sender, EventArgs e)
        {
            FormCrearCurso form = new FormCrearCurso();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CargarCursos();
            }
        }
    }
}
