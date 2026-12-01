using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop.Services
{
    internal class AuthClient
    {
        public static async Task<LoginResponse> Login(string username, string password)
        {
            var data = new
            {
                username,
                password
            };

            string json = JsonSerializer.Serialize(data);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            var response = await ApiClient.Client.PostAsync("/api/auth/login", content);
            string result = await response.Content.ReadAsStringAsync();

            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(
                result,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            return loginResponse;
        }

        public static void Logout()
        {
            var response = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (response == DialogResult.Yes)
            {
                ApiClient.RemoveToken();
            }
        }
    }
}
