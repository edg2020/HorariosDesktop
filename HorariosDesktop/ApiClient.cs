using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace HorariosDesktop
{
    internal class ApiClient
    {
        public static HttpClient Client { get; } = new HttpClient();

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
    }
}
