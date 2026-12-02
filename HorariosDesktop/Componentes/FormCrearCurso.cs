using HorariosDesktop.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace HorariosDesktop.Componentes
{
    public partial class FormCrearCurso : Form
    {
        public FormCrearCurso()
        {
            InitializeComponent();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            String nombreCurso = txtNombre.Text.Trim();
            DateTime fechaInicio = dtpFechaInicio.Value.Date;
            DateTime fechaFin = dtpFechaFin.Value.Date;

            if (string.IsNullOrWhiteSpace(nombreCurso))
            {
                MessageBox.Show(
                    "Los datos no están completos",
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                txtNombre.Focus();
                return;
            }

            if (fechaFin < fechaInicio)
            {
                MessageBox.Show(
                    "La fecha de fin no puede ser anterior a la fecha de inicio",
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                dtpFechaFin.Focus();
                return;
            }

            var data = new
            {
                nombre = nombreCurso,
                fechaInicio = fechaInicio.ToString("yyyy-MM-dd"),
                fechaFin = fechaFin.ToString("yyyy-MM-dd")
            };

            string json = JsonSerializer.Serialize(data);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            btnGuardar.Enabled = false;

            try {
                var res = await ApiClient.Post("/api/admin/cursos/crear", content);
                var resJson = JsonSerializer.Deserialize<Response>(
                    res,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );
                if (resJson.status)
                {
                    DialogResult = DialogResult.OK;
                } else {
                    MessageBox.Show(
                        resJson.mensaje,
                        "Ha ocurrido un error creando el curso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            } catch (Exception ex) {
                MessageBox.Show(
                    ex.Message,
                    "Ha ocurrido un error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                 );
            } finally {
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}