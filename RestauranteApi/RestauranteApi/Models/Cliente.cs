using System.Text.RegularExpressions;
using RestauranteApi.Exceptions;

namespace RestauranteApi.Models;

public class Cliente
{
    public string Dni { get; }
    public string NombreCompleto { get; }
    public string Telefono { get; }

    public Cliente(string dni, string nombreCompleto, string telefono)
    {
        if (string.IsNullOrWhiteSpace(dni) || !Regex.IsMatch(dni, @"^\d{8}$"))
            throw new ReglaNegocioException("El DNI debe contener exactamente 8 dígitos.");

        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new ReglaNegocioException("El nombre completo es obligatorio.");

        if (string.IsNullOrWhiteSpace(telefono))
            throw new ReglaNegocioException("El teléfono es obligatorio.");

        Dni = dni;
        NombreCompleto = nombreCompleto;
        Telefono = telefono;
    }
}
