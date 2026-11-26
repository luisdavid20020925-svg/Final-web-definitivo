namespace RestauranteApi.Dtos;

public class LoginResponse
{
    public string Token { get; set; } = "";
    public DateTime Expira { get; set; }
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
}
