using System;
using System.Collections.Generic;

namespace RestauranteApi.Modelos;

public partial class Cliente
{
    public int Id { get; set; }

    public string Dni { get; set; } = null!;

    public string NombreCompleto { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
