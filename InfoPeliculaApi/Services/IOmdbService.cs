namespace InfoPeliculaApi.Services
{
    public interface IOmdbService
    {
        Task<string> BuscarPeliculaPorNombre(string nombre);
    }
}
