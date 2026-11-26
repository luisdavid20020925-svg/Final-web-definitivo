namespace RestauranteApi.Excepciones;

// 401: correo o clave incorrectos al iniciar sesión
public class CredencialesInvalidasException : Exception
{
    public CredencialesInvalidasException(string mensaje)
        : base(mensaje)
    {
    }
}
