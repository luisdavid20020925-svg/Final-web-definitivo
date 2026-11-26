using System.Security.Claims;
using RestauranteApi.Constantes;

namespace RestauranteApi.Seguridad;

// Datos del usuario que hizo la petición, leídos desde su token JWT
public class UsuarioActual
{
    public int Id { get; set; }
    public string Rol { get; set; } = "";
    public int? ClienteId { get; set; }
    public int? MeseroId { get; set; }

    public bool EsAdmin => Rol == Roles.Admin;
    public bool EsMesero => Rol == Roles.Mesero;
    public bool EsCliente => Rol == Roles.Cliente;

    public static UsuarioActual DesdeClaims(ClaimsPrincipal usuario)
    {
        return new UsuarioActual
        {
            Id = int.Parse(usuario.FindFirstValue(NombresClaims.IdUsuario)!),
            Rol = usuario.FindFirstValue(NombresClaims.Rol)!,
            ClienteId = LeerEnteroOpcional(usuario, NombresClaims.ClienteId),
            MeseroId = LeerEnteroOpcional(usuario, NombresClaims.MeseroId)
        };
    }

    private static int? LeerEnteroOpcional(ClaimsPrincipal usuario, string nombreClaim)
    {
        string? valor = usuario.FindFirstValue(nombreClaim);
        return valor == null ? null : int.Parse(valor);
    }
}
