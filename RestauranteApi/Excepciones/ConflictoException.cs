namespace RestauranteApi.Excepciones;

public class ConflictoException : Exception
{
    public ConflictoException(string mensaje)
        : base(mensaje)
    {
    }
}
