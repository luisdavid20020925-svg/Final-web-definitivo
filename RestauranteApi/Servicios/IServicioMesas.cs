using RestauranteApi.Dtos;

namespace RestauranteApi.Servicios;

public interface IServicioMesas
{
    Task<List<MesaResponse>> ListarAsync(DateTime? fechaHora);
    Task<MesaResponse> ObtenerPorNumeroAsync(int numero);
    Task<MesaResponse> CrearAsync(CrearMesaRequest peticion);
    Task<MesaResponse> ActualizarAsync(int numero, ActualizarMesaRequest peticion);
}
