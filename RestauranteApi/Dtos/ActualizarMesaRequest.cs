using System.ComponentModel.DataAnnotations;

namespace RestauranteApi.Dtos;

public class ActualizarMesaRequest
{
    [Required(ErrorMessage = "La capacidad es obligatoria.")]
    [Range(1, 12, ErrorMessage = "La capacidad debe estar entre 1 y 12 personas.")]
    public int? Capacidad { get; set; }

    // null = la mesa queda sin mesero asignado
    public int? MeseroId { get; set; }
}
