using RestauranteApi.Dtos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Seguridad;

public interface IServicioToken
{
    LoginResponse GenerarToken(Usuario usuario);
}
