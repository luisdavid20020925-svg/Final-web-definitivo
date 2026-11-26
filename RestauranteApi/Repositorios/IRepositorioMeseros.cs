using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public interface IRepositorioMeseros
{
    Task<List<Mesero>> ObtenerTodosAsync();
    Task<Mesero?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteDniAsync(string dni);
    Task AgregarAsync(Mesero mesero);
    Task ActualizarAsync(Mesero mesero);
}
