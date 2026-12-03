using HorariosDesktop.Model;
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
                var res = await ApiClient.Get("/api/admin/solicitudes");
                var datos = JsonSerializer.Deserialize<List<Solicitud>>(
                    res,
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