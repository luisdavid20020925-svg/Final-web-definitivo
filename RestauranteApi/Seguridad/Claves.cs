namespace RestauranteApi.Seguridad;

// Las claves nunca se guardan en texto plano: se guarda su hash BCrypt
public static class Claves
{
    public static string Encriptar(string clave)
    {
        return BCrypt.Net.BCrypt.HashPassword(clave);
    }

    public static bool Verificar(string clave, string claveHash)
    {
        return BCrypt.Net.BCrypt.Verify(clave, claveHash);
    }
}
