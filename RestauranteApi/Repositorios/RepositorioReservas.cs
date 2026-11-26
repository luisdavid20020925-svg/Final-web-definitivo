using Microsoft.EntityFrameworkCore;
using RestauranteApi.Constantes;
using RestauranteApi.Datos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public class RepositorioReservas : IRepositorioReservas
{
    private readonly RestauranteDbContext contexto;

    public RepositorioReservas(RestauranteDbContext contexto)
    {
        this.contexto = contexto;
    }

    // Consulta base: siempre trae el cliente, la mesa (con su mesero) y el mesero que atendió
    private IQueryable<Reserva> ConDetalle()
    {
        return contexto.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.Mesa).ThenInclude(m => m.Mesero)
            .Include(r => r.MeseroAtencion);
    }

    public async Task<List<Reserva>> ObtenerTodasAsync()
    {
        return await ConDetalle()
            .OrderByDescending(r => r.FechaHora)
            .ToListAsync();
    }

    public async Task<Reserva?> ObtenerPorIdAsync(int id)
    {
        return await ConDetalle().FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Reserva>> ObtenerPorClienteAsync(int clienteId)
    {
        return await ConDetalle()
            .Where(r => r.ClienteId == clienteId)
            .OrderByDescending(r => r.FechaHora)
            .ToListAsync();
    }

    public async Task<List<Reserva>> ObtenerConfirmadasPorMeseroAsync(int meseroId)
    {
        return await ConDetalle()
            .Where(r => r.Mesa.MeseroId == meseroId && r.Estado == EstadosReserva.Confirmada)
            .OrderBy(r => r.FechaHora)
            .ToListAsync();
    }

    public async Task<bool> ExisteCruceAsync(int mesaId, DateTime fechaHora, int minutos, int idReservaExcluida)
    {
        DateTime desde = fechaHora.AddMinutes(-minutos);
        DateTime hasta = fechaHora.AddMinutes(minutos);

        return await contexto.Reservas.AnyAsync(r =>
            r.MesaId == mesaId &&
            r.Id != idReservaExcluida &&
            r.Estado == EstadosReserva.Confirmada &&
            r.FechaHora > desde &&
            r.FechaHora < hasta);
    }

    public async Task<List<int>> ObtenerIdsMesasOcupadasAsync(DateTime fechaHora, int minutos)
    {
        DateTime desde = fechaHora.AddMinutes(-minutos);
        DateTime hasta = fechaHora.AddMinutes(minutos);

        return await contexto.Reservas
            .Where(r => r.Estado == EstadosReserva.Confirmada && r.FechaHora > desde && r.FechaHora < hasta)
            .Select(r => r.MesaId)
            .Distinct()
            .ToListAsync();
    }

    public async Task AgregarAsync(Reserva reserva)
    {
        contexto.Reservas.Add(reserva);
        await contexto.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Reserva reserva)
    {
        contexto.Reservas.Update(reserva);
        await contexto.SaveChangesAsync();
    }
}
