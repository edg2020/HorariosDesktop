using HorariosDesktop.Services;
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

        private static AuthClient authclient = new AuthClient();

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
                var res = await AuthClient.Login(username, password);
                if (res.status)
                {
                    ApiClient.SetToken(res.token);
                    this.DialogResult = DialogResult.OK;
                } else
                {
                    MessageBox.Show(
                        res.mensaje,
                        "Error de inicio de sesión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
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

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
