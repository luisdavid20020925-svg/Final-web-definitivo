using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RestauranteApi.Dtos;
using RestauranteApi.Modelos;

namespace RestauranteApi.Seguridad;

// Crea el token JWT firmado que el usuario enviará en cada petición (Authorization: Bearer <token>)
public class ServicioToken : IServicioToken
{
    private readonly JwtOpciones opciones;

    public ServicioToken(IOptions<JwtOpciones> opciones)
    {
        this.opciones = opciones.Value;
    }

    public LoginResponse GenerarToken(Usuario usuario)
    {
        List<Claim> claims = new List<Claim>
        {
            new Claim(NombresClaims.IdUsuario, usuario.Id.ToString()),
            new Claim(NombresClaims.Correo, usuario.Correo),
            new Claim(NombresClaims.Rol, usuario.Rol)
        };

        if (usuario.ClienteId != null)
        {
            claims.Add(new Claim(NombresClaims.ClienteId, usuario.ClienteId.Value.ToString()));
        }
        if (usuario.MeseroId != null)
        {
            claims.Add(new Claim(NombresClaims.MeseroId, usuario.MeseroId.Value.ToString()));
        }

        SymmetricSecurityKey llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opciones.Clave));
        DateTime expira = DateTime.UtcNow.AddMinutes(opciones.MinutosExpiracion);

        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = opciones.Emisor,
            Audience = opciones.Audiencia,
            Expires = expira,
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256)
        };

        string token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new LoginResponse
        {
            Token = token,
            Expira = expira,
            Correo = usuario.Correo,
            Rol = usuario.Rol
        };
    }
}
