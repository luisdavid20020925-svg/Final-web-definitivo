using RestauranteApi.Modelos;

namespace RestauranteApi.Repositorios;

public interface IRepositorioReservas
{
    Task<List<Reserva>> ObtenerTodasAsync();
    Task<Reserva?> ObtenerPorIdAsync(int id);
    Task<List<Reserva>> ObtenerPorClienteAsync(int clienteId);
    Task<List<Reserva>> ObtenerConfirmadasPorMeseroAsync(int meseroId);

    // true si la mesa ya tiene una reserva confirmada a menos de "minutos" de la fecha indicada
    Task<bool> ExisteCruceAsync(int mesaId, DateTime fechaHora, int minutos, int idReservaExcluida);

    // Ids de las mesas que ya están ocupadas cerca de esa fecha y hora
    Task<List<int>> ObtenerIdsMesasOcupadasAsync(DateTime fechaHora, int minutos);

    Task AgregarAsync(Reserva reserva);
    Task ActualizarAsync(Reserva reserva);
}
