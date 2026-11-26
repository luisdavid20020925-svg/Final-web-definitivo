using RestauranteApi.Dtos;

namespace RestauranteApi.Servicios;

public interface IServicioMeseros
{
    Task<List<MeseroResponse>> ObtenerTodosAsync();
    Task<MeseroResponse> ObtenerPorIdAsync(int id);
    Task<MeseroResponse> CrearAsync(CrearMeseroRequest peticion);
    Task<MeseroResponse> ActualizarAsync(int id, ActualizarMeseroRequest peticion);
}
