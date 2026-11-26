using Microsoft.EntityFrameworkCore;
using RestauranteApi.Datos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public class RepositorioMeseros : IRepositorioMeseros
{
    private readonly RestauranteDbContext contexto;

    public RepositorioMeseros(RestauranteDbContext contexto)
    {
        this.contexto = contexto;
    }

    public async Task<List<Mesero>> ObtenerTodosAsync()
    {
        return await contexto.Meseros
            .Include(m => m.Mesas)
            .Include(m => m.Usuarios)
            .OrderBy(m => m.NombreCompleto)
            .ToListAsync();
    }

    public async Task<Mesero?> ObtenerPorIdAsync(int id)
    {
        return await contexto.Meseros
            .Include(m => m.Mesas)
            .Include(m => m.Usuarios)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> ExisteDniAsync(string dni)
    {
        return await contexto.Meseros.AnyAsync(m => m.Dni == dni);
    }

    // Guarda el mesero y su usuario (mesero.Usuarios) en una sola operación
    public async Task AgregarAsync(Mesero mesero)
    {
        contexto.Meseros.Add(mesero);
        await contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Mesero mesero)
    {
        contexto.Meseros.Update(mesero);
        await contexto.SaveChangesAsync();
    }
}
