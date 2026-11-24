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
    public partial class RegistroProfes : Form
    {
        public RegistroProfes()
        {
            InitializeComponent();
            CargarProfesores();
        }

        private async void CargarProfesores()
        {
            try {
                string urlAdminProfesores = "http://localhost:8080/api/admin/profesores";
                var url = new Uri(urlAdminProfesores);

                var response = await ApiClient.Client.GetAsync(url);

                string json = await response.Content.ReadAsStringAsync();

                var datos = JsonSerializer.Deserialize<List<Profesor>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                dataGridView1.DataSource = datos;
            } catch (Exception ex) {
                MessageBox.Show($"Error al cargar los profesores: {ex.Message}");
            }
        }
    }
}
