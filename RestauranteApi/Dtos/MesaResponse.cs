using RestauranteApi.Modelos;

namespace RestauranteApi.Dtos;

public class MesaResponse
{
    public int Numero { get; set; }
    public int Capacidad { get; set; }
    public int? MeseroId { get; set; }
    public string? NombreMesero { get; set; }

    // Requiere que el repositorio cargue Mesero (Include)
    public static MesaResponse Desde(Mesa mesa)
    {
        return new MesaResponse
        {
            Numero = mesa.Numero,
            Capacidad = mesa.Capacidad,
            MeseroId = mesa.MeseroId,
            NombreMesero = mesa.Mesero?.NombreCompleto
        };
    }
}
