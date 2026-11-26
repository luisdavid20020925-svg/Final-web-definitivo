using RestauranteApi.Dtos;
using RestauranteApi.Seguridad;

namespace RestauranteApi.Servicios;

public interface IServicioReservas
{
    Task<List<ReservaResponse>> ObtenerTodasAsync();
    Task<ReservaResponse> ObtenerPorIdAsync(int id, UsuarioActual usuario);
    Task<List<ReservaResponse>> ObtenerHistorialClienteAsync(UsuarioActual usuario);
    Task<List<ReservaResponse>> ObtenerAsignadasMeseroAsync(UsuarioActual usuario);
    Task<ReservaResponse> CrearAsync(CrearReservaRequest peticion, UsuarioActual usuario);
    Task<ReservaResponse> ActualizarAsync(int id, ActualizarReservaRequest peticion, UsuarioActual usuario);
    Task CancelarAsync(int id, UsuarioActual usuario);
    Task<ReservaResponse> RegistrarAsistenciaAsync(int id, UsuarioActual usuario);
}
