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
    public partial class RegistroSolicitudes : Form
    {
        public RegistroSolicitudes()
        {
            InitializeComponent();
            CargarSolicitudes();
        }

        private async void CargarSolicitudes()
        {
            try {
                string urlAdminSolicitudes = "http://localhost:8080/api/admin/solicitudes";
                var url = new Uri(urlAdminSolicitudes);

                var response = await ApiClient.Client.GetAsync(url);

                string json = await response.Content.ReadAsStringAsync();

                var datos = JsonSerializer.Deserialize<List<Solicitud>>(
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
