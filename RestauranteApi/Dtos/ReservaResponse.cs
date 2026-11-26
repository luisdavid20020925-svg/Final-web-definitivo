using RestauranteApi.Modelos;

namespace RestauranteApi.Dtos;

public class ReservaResponse
{
    public int Id { get; set; }
    public string ClienteDni { get; set; } = "";
    public string NombreCliente { get; set; } = "";
    public int NumeroMesa { get; set; }
    public DateTime FechaHora { get; set; }
    public int CantidadPersonas { get; set; }
    public string Estado { get; set; } = "";
    public DateTime? FechaAtencion { get; set; }
    public string? AtendidoPor { get; set; }

    // Requiere que el repositorio cargue Cliente, Mesa y MeseroAtencion (Include)
    public static ReservaResponse Desde(Reserva reserva)
    {
        return new ReservaResponse
        {
            Id = reserva.Id,
            ClienteDni = reserva.Cliente.Dni,
            NombreCliente = reserva.Cliente.NombreCompleto,
            NumeroMesa = reserva.Mesa.Numero,
            FechaHora = reserva.FechaHora,
            CantidadPersonas = reserva.CantidadPersonas,
            Estado = reserva.Estado,
            FechaAtencion = reserva.FechaAtencion,
            AtendidoPor = reserva.MeseroAtencion?.NombreCompleto
        };
    }
}
