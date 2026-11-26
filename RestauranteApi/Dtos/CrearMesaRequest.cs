using System.ComponentModel.DataAnnotations;

namespace RestauranteApi.Dtos;

public class CrearMesaRequest
{
    [Required(ErrorMessage = "El número de mesa es obligatorio.")]
    [Range(1, 100, ErrorMessage = "El número de mesa debe estar entre 1 y 100.")]
    public int? Numero { get; set; }

    [Required(ErrorMessage = "La capacidad es obligatoria.")]
    [Range(1, 12, ErrorMessage = "La capacidad debe estar entre 1 y 12 personas.")]
    public int? Capacidad { get; set; }

    // Opcional: mesero que atenderá la mesa
    public int? MeseroId { get; set; }
}
