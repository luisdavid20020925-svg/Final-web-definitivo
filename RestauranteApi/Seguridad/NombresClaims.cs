namespace RestauranteApi.Seguridad;

// Nombres de los datos (claims) que viajan dentro del token JWT
public static class NombresClaims
{
    public const string IdUsuario = "id";
    public const string Correo = "correo";
    public const string Rol = "rol";
    public const string ClienteId = "clienteId";
    public const string MeseroId = "meseroId";
}
