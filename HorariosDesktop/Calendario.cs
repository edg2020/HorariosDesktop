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
    public partial class Calendario : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public Calendario()
        {
            InitializeComponent();
        }

        private async void bloquearBtn_Click(object sender, EventArgs e)
        {

            DateTime inicio = diaCalendario.SelectionRange.Start.Date;
            DateTime fin = diaCalendario.SelectionRange.End.Date;

            DateTime[] fechas = Enumerable.Range(0, (fin - inicio).Days + 1)
                .Select(d => inicio.AddDays(d))
                .ToArray();

            if (fechas.Length == 0)
            {
                MessageBox.Show(
                    "Selecciona al menos un dia",
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                 );
                return;
            }

            string json = JsonSerializer.Serialize(fechas);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            try
            {
                var res = await ApiClient.Post("/api/admin/calendario/bloquear", content);
                MessageBox.Show(res);
            } catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                 );
            }
        }
        
        private async void desbloquearBtn_Click(object sender, EventArgs e)
        {
            DateTime inicio = diaCalendario.SelectionRange.Start.Date;
            DateTime fin = diaCalendario.SelectionRange.End.Date;

            DateTime[] fechas = Enumerable.Range(0, (fin - inicio).Days + 1)
                .Select(d => inicio.AddDays(d))
                .ToArray();

            if (fechas.Length == 0)
            {
                MessageBox.Show(
                    "Selecciona al menos un dia",
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                 );
                return;
            }

            string json = JsonSerializer.Serialize(fechas);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            try
            {
                var res = await ApiClient.Post("/api/admin/calendario/desbloquear", content);
                MessageBox.Show(res);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                 );
            }
        }

        private void Calendario_Load(object sender, EventArgs e)
        {

        }
    }
}
