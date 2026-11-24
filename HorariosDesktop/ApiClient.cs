using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace HorariosDesktop
{
    internal class ApiClient
    {
        public static CookieContainer Cookies { get; } = new CookieContainer();

        private static readonly HttpClientHandler handler = new HttpClientHandler
        {
            CookieContainer = Cookies,
            UseCookies = true
        };

        public static HttpClient Client { get; } = new HttpClient(handler);

        public static void SetToken(string token, Uri url)
        {
            var cookie = new Cookie("token", token, "/");
            Cookies.Add(url, cookie);
        }
    }
}
