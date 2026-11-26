namespace RestauranteApi.Seguridad;

// Valores de la sección "Jwt" del appsettings.json
public class JwtOpciones
{
    public string Clave { get; set; } = "";
    public string Emisor { get; set; } = "";
    public string Audiencia { get; set; } = "";
    public int MinutosExpiracion { get; set; } = 120;
}
