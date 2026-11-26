using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public interface IRepositorioMesas
{
    Task<List<Mesa>> ObtenerTodasAsync();
    Task<Mesa?> ObtenerPorNumeroAsync(int numero);
    Task AgregarAsync(Mesa mesa);
    Task ActualizarAsync(Mesa mesa);
}
