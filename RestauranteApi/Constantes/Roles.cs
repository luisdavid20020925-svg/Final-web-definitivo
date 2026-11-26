namespace RestauranteApi.Constantes;

// Roles del sistema. Se usan en [Authorize(Roles = ...)] y se guardan en la tabla Usuarios.
public static class Roles
{
    public const string Admin = "ADMIN";
    public const string Mesero = "MESERO";
    public const string Cliente = "CLIENTE";

    // Combinaciones usadas en varios endpoints
    public const string AdminOMesero = Admin + "," + Mesero;
    public const string AdminOCliente = Admin + "," + Cliente;
}
