using System.Net.Http;
using System.Threading.Tasks;

namespace InfoPeliculaApi.Services
{
    public class OmdbService : IOmdbService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OmdbService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<string> BuscarPeliculaPorNombre(string nombre)
        {
            string apiKey = "d8171e21";
            string url = $"https://www.omdbapi.com/?t={nombre}&apikey={apiKey}";

            var cliente = _httpClientFactory.CreateClient();
            var respuesta = await cliente.GetAsync(url);

            return await respuesta.Content.ReadAsStringAsync();
        }
    }
}
