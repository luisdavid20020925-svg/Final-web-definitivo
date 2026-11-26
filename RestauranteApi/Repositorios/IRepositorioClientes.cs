using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public interface IRepositorioClientes
{
    Task<List<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<Cliente?> ObtenerPorDniAsync(string dni);
    Task<bool> TieneReservasAsync(int clienteId);
    Task AgregarAsync(Cliente cliente);
    Task ActualizarAsync(Cliente cliente);
    Task EliminarAsync(Cliente cliente);
}
