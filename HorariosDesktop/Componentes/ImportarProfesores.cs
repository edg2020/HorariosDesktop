using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HorariosDesktop.Componentes
{
    public partial class ImportarProfesores : Form
    {
        private string _rutaArchivo;

        public ImportarProfesores()
        {
            InitializeComponent();
        }

        private void BtnSeleccionar_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Archivos XML|*.xml";
                dialog.Title = "Seleccionar archivo XML";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                _rutaArchivo = dialog.FileName;
            }

            try
            {
                // Validar que es XML válido
                XDocument.Load(_rutaArchivo);

                // Mostrar 10 primeras líneas
                var lineas = File.ReadAllLines(_rutaArchivo).Take(10).ToList();
                txtPreview.Text = string.Join(Environment.NewLine, lineas);

                // Habilitar botón importar
                btnImportar.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al parsear el XML:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnImportar_Click(object sender, EventArgs e)
        {
            try
            {
                var xdoc = XDocument.Load(_rutaArchivo);

                // Adaptar a tu estructura XML real
                var profesores = xdoc.Root.Elements()
                    .Select(el => new
                    {
                        Nombre = (string)el.Element("Nombre"),
                        Email = (string)el.Element("Email")
                    })
                    .ToList();

                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri("https://tu-api.com/api/");

                    var response = await httpClient.PostAsJsonAsync("profesores/importar", profesores);

                    if (response.IsSuccessStatusCode)
                        MessageBox.Show("Se importaron " + profesores.Count + " profesores.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Error: " + (int)response.StatusCode + " - "
                            + await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al importar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}