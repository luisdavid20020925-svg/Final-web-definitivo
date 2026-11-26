using Microsoft.EntityFrameworkCore;
using RestauranteApi.Datos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public class RepositorioClientes : IRepositorioClientes
{
    private readonly RestauranteDbContext contexto;

    public RepositorioClientes(RestauranteDbContext contexto)
    {
        this.contexto = contexto;
    }

    public async Task<List<Cliente>> ObtenerTodosAsync()
    {
        return await contexto.Clientes
            .OrderBy(c => c.NombreCompleto)
            .ToListAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        return await contexto.Clientes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente?> ObtenerPorDniAsync(string dni)
    {
        return await contexto.Clientes.FirstOrDefaultAsync(c => c.Dni == dni);
    }

    public async Task<bool> TieneReservasAsync(int clienteId)
    {
        return await contexto.Reservas.AnyAsync(r => r.ClienteId == clienteId);
    }

    public async Task AgregarAsync(Cliente cliente)
    {
        contexto.Clientes.Add(cliente);
        await contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Cliente cliente)
    {
        contexto.Clientes.Update(cliente);
        await contexto.SaveChangesAsync();
    }

    public async Task EliminarAsync(Cliente cliente)
    {
        contexto.Clientes.Remove(cliente);
        await contexto.SaveChangesAsync();
    }
}
