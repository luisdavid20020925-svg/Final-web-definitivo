using RestauranteApi.Modelos;

namespace RestauranteApi.Dtos;

public class ClienteResponse
{
    public int Id { get; set; }
    public string Dni { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaRegistro { get; set; }

    public static ClienteResponse Desde(Cliente cliente)
    {
        return new ClienteResponse
        {
            Id = cliente.Id,
            Dni = cliente.Dni,
            NombreCompleto = cliente.NombreCompleto,
            Telefono = cliente.Telefono,
            FechaRegistro = cliente.FechaRegistro
        };
    }
}
