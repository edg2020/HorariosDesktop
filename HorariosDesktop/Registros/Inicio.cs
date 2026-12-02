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
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
            CargarAnaliticas();
        }

        private async void CargarAnaliticas()
        {
            try
            {
                var res = await ApiClient.Get("/api/admin/analiticas");
                var datos = JsonSerializer.Deserialize<Analiticas>(
                    res,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
                nombramientosNumero.Text = datos.nombramientos.ToString();
                solicitudesNumero.Text = datos.solicitudes.ToString();
                cursosNumero.Text = datos.cursos.ToString();
                profesoresNumero.Text = datos.profesores.ToString();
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
    }
}
