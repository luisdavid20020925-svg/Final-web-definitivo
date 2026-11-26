using System.ComponentModel.DataAnnotations;

namespace RestauranteApi.Dtos;

// El ADMIN registra un cliente sin cuenta de usuario (ej. reserva por teléfono)
public class CrearClienteRequest
{
    [Required(ErrorMessage = "El DNI es obligatorio.")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener exactamente 8 números.")]
    public string Dni { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string NombreCompleto { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{6,20}$", ErrorMessage = "El teléfono debe tener entre 6 y 20 números.")]
    public string Telefono { get; set; } = "";
}
