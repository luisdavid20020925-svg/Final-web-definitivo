using Microsoft.EntityFrameworkCore;
using RestauranteApi.Datos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public class RepositorioUsuarios : IRepositorioUsuarios
{
    private readonly RestauranteDbContext contexto;

    public RepositorioUsuarios(RestauranteDbContext contexto)
    {
        this.contexto = contexto;
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
    {
        return await contexto.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);
    }

    public async Task<bool> ExisteCorreoAsync(string correo)
    {
        return await contexto.Usuarios.AnyAsync(u => u.Correo == correo);
    }

    public async Task<bool> ExisteParaClienteAsync(int clienteId)
    {
        return await contexto.Usuarios.AnyAsync(u => u.ClienteId == clienteId);
    }

    // Si usuario.Cliente es nuevo, EF guarda primero el cliente y luego el usuario
    public async Task AgregarAsync(Usuario usuario)
    {
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();
    }
}
