using RestauranteApi.Modelos;

namespace RestauranteApi.Dtos;

public class MeseroResponse
{
    public int Id { get; set; }
    public string Dni { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string? Correo { get; set; }
    public List<int> MesasAsignadas { get; set; } = new List<int>();

    // Requiere que el repositorio cargue Mesas y Usuarios (Include)
    public static MeseroResponse Desde(Mesero mesero)
    {
        return new MeseroResponse
        {
            Id = mesero.Id,
            Dni = mesero.Dni,
            NombreCompleto = mesero.NombreCompleto,
            Telefono = mesero.Telefono,
            Correo = mesero.Usuarios.Select(u => u.Correo).FirstOrDefault(),
            MesasAsignadas = mesero.Mesas.Select(m => m.Numero).OrderBy(n => n).ToList()
        };
    }
}
