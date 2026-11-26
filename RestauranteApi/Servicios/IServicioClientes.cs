using RestauranteApi.Dtos;

namespace RestauranteApi.Servicios;

public interface IServicioClientes
{
    Task<List<ClienteResponse>> ObtenerTodosAsync();
    Task<ClienteResponse> ObtenerPorDniAsync(string dni);
    Task<ClienteResponse> CrearAsync(CrearClienteRequest peticion);
    Task<ClienteResponse> ActualizarAsync(string dni, ActualizarClienteRequest peticion);
    Task EliminarAsync(string dni);
}
