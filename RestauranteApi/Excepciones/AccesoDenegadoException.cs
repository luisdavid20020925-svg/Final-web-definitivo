namespace RestauranteApi.Excepciones;

// 403: el usuario tiene sesión, pero el recurso no le pertenece (ej. la reserva de otro cliente)
public class AccesoDenegadoException : Exception
{
    public AccesoDenegadoException(string mensaje)
        : base(mensaje)
    {
    }
}
