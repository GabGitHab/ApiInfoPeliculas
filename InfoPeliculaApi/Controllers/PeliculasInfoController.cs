using Microsoft.AspNetCore.Mvc;
using InfoPeliculaApi.Services;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading.Tasks;

namespace InfoPeliculaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeliculasInfoController : ControllerBase
    {
        private readonly IOmdbService _omdbService;
        

        public PeliculasInfoController(IOmdbService omdbService, ILogger<PeliculasInfoController> logger, IHttpClientFactory httpClientFactory)
        {
            _omdbService = omdbService;
            
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarPelicula(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("Debe especificar el nombre de la película.");

            string resultado = await _omdbService.BuscarPeliculaPorNombre(nombre);
            return Content(resultado, "application/json");
        }
    }
}
