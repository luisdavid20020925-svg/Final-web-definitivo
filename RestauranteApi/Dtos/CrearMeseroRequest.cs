using System.ComponentModel.DataAnnotations;

namespace RestauranteApi.Dtos;

// El ADMIN registra al mesero junto con su cuenta de usuario (rol MESERO)
public class CrearMeseroRequest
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

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(100, ErrorMessage = "El correo no puede tener más de 100 caracteres.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "La clave debe tener entre 6 y 50 caracteres.")]
    public string Clave { get; set; } = "";
}
