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
                string urlAdminCursos = "http://localhost:8080/api/admin/cursos";
                var url = new Uri(urlAdminCursos);

                var response = await ApiClient.Client.GetAsync(url);

                string json = await response.Content.ReadAsStringAsync();

                var datos = JsonSerializer.Deserialize<List<Curso>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                dataGridView1.DataSource = datos;
            } catch (Exception ex) {
                MessageBox.Show($"Error al cargar las solicitues: {ex.Message}");
            }
        }
    }
}
