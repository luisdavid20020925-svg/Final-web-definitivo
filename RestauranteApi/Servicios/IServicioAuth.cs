using RestauranteApi.Dtos;

namespace RestauranteApi.Servicios;

public interface IServicioAuth
{
    Task<LoginResponse> IniciarSesionAsync(LoginRequest peticion);
    Task<ClienteResponse> RegistrarClienteAsync(RegistroClienteRequest peticion);
}
