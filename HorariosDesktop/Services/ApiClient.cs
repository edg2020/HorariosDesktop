using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop
{
    internal class ApiClient
    {
        private static readonly string BaseUrl = "http://localhost:8080";

        public static HttpClient Client { get; } = new HttpClient()
        {
            BaseAddress = new Uri(BaseUrl)
        };

        public static void SetToken(string token)
        {
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public static void RemoveToken()
        {
            Client.DefaultRequestHeaders.Authorization = null;
        }

        public static string GetToken()
        {
            return Client.DefaultRequestHeaders.Authorization?.Parameter;
        }

        public static async Task<string> Get(string endpoint)
        {
            var response = await Client.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }

        public static async Task<string> Post(string endpoint, HttpContent content)
        {
            var response = await Client.PostAsync(endpoint, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}