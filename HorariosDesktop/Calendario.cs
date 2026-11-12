using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop
{
    public partial class Calendario : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public Calendario()
        {
            InitializeComponent();
        }

        private async void bloquearBtn_Click(object sender, EventArgs e)
        {
            DateTime fecha = diaCalendario.SelectionStart;
            long timestamp = new DateTimeOffset(fecha).ToUnixTimeSeconds();

            try
            {
                string url = "http://localhost:8080/api/calendario/bloquear";
                var data = new { idDia = timestamp};
                var json = System.Text.Json.JsonSerializer.Serialize(data);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Día bloqueado correctamente.");
                }
                else
                {
                    MessageBox.Show($"Error al bloquear el día: {responseString}");
                }
            } catch (Exception ex)
            {
                MessageBox.Show($"Error al bloquear el día: {ex.Message}");
            }
        }

        private void desbloquearBtn_Click(object sender, EventArgs e)
        {

        }

        private void Calendario_Load(object sender, EventArgs e)
        {

        }
    }
}
