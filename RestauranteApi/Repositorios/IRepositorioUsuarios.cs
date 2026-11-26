using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public interface IRepositorioUsuarios
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo);
    Task<bool> ExisteCorreoAsync(string correo);
    Task<bool> ExisteParaClienteAsync(int clienteId);
    Task AgregarAsync(Usuario usuario);
}
