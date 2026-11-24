using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            CentrarPanel();

            password.UseSystemPasswordChar = true;
        }

        private static readonly HttpClient client = new HttpClient();

        private void CentrarPanel()
        {
            panelLogin.Left = (this.ClientSize.Width - panelLogin.Width) / 2;
            panelLogin.Top = (this.ClientSize.Height - panelLogin.Height) / 2;
        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void loginBtn_Click(object sender, EventArgs e)
        {
            String username = this.username.Text;
            String password = this.password.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string loginUrl = "http://localhost:8080/api/auth/login";
                var url = new Uri(loginUrl);

                var handler = new HttpClientHandler
                {
                    CookieContainer = new CookieContainer(),
                    UseCookies = true
                };

                using (var client = new HttpClient(handler))
                {
                    var data = new
                    {
                        username = username,
                        password = password
                    };

                    string json = JsonSerializer.Serialize(data);

                    var content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await ApiClient.Client.PostAsync(url, content);

                    string result = await response.Content.ReadAsStringAsync();

                    LoginResponse loginResponse = JsonSerializer.Deserialize<LoginResponse>(
                        result,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                    if (loginResponse.status)
                    {
                        Cookie[] cookies = response.Headers.GetValues("Set-Cookie")
                            .Select(cookie => new Cookie(cookie.Split('=')[0], cookie.Split('=')[1].Split(';')[0]))
                            .ToArray();

                        string token = cookies.FirstOrDefault(c => c.Name == "token")?.Value;
                        
                        if (token != null)
                        {
                            ApiClient.SetToken(token, url);
                        }

                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show(
                            loginResponse.mensaje,
                            "Error de inicio de sesión",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                     "Ocurrió un error al intentar iniciar sesión: " + ex.Message,
                     "Error de inicio de sesión",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error
                 );
            }
        }
    }
}
