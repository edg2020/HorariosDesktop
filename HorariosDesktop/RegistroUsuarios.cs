using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop
{
    public partial class RegistroUsuarios : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public RegistroUsuarios()
        {
            InitializeComponent();
            CargarUsuarios();
        }

        private void RegistroProfesores_Load(object sender, EventArgs e)
        {

        }

        private async void CargarUsuarios()
        {
            try
            {
                string urlAdminUsuarios = "http://localhost:8080/api/admin/usuarios";
                var url = new Uri(urlAdminUsuarios);

                var response = await ApiClient.Client.GetAsync(url);

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    MessageBox.Show($"Error al cargar los usuarios, status {response.StatusCode}");
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();


                var datos = JsonSerializer.Deserialize<List<Usuario>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
                 
                dataGridView1.DataSource = datos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los usuarios: {ex.Message}");
            }
        }

        private void usuarios_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
