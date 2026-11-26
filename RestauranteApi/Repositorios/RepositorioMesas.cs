using Microsoft.EntityFrameworkCore;
using RestauranteApi.Datos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public class RepositorioMesas : IRepositorioMesas
{
    private readonly RestauranteDbContext contexto;

    public RepositorioMesas(RestauranteDbContext contexto)
    {
        this.contexto = contexto;
    }

    public async Task<List<Mesa>> ObtenerTodasAsync()
    {
        return await contexto.Mesas
            .Include(m => m.Mesero)
            .OrderBy(m => m.Numero)
            .ToListAsync();
    }

    public async Task<Mesa?> ObtenerPorNumeroAsync(int numero)
    {
        return await contexto.Mesas
            .Include(m => m.Mesero)
            .FirstOrDefaultAsync(m => m.Numero == numero);
    }

    public async Task AgregarAsync(Mesa mesa)
    {
        contexto.Mesas.Add(mesa);
        await contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Mesa mesa)
    {
        contexto.Mesas.Update(mesa);
        await contexto.SaveChangesAsync();
    }
}
