using System.ComponentModel.DataAnnotations;

namespace RestauranteApi.Dtos;

public class ActualizarClienteRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string NombreCompleto { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{6,20}$", ErrorMessage = "El teléfono debe tener entre 6 y 20 números.")]
    public string Telefono { get; set; } = "";
}
