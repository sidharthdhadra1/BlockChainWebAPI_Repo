using System.Net.Http;
using System.Threading.Tasks;

namespace Infrastructure.Clients
{
    public class BlockCypherClient
    {
        private readonly HttpClient _http;
        public BlockCypherClient(HttpClient http) => _http = http;

        public async Task<string> GetChainAsync(string url)
        {
            var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsStringAsync();
        }
    }
}
