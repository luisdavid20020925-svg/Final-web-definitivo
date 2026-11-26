using System;
using System.Collections.Generic;

namespace RestauranteApi.Modelos;

public partial class Usuario
{
    public int Id { get; set; }

    public string Correo { get; set; } = null!;

    public string ClaveHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public int? ClienteId { get; set; }

    public int? MeseroId { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Mesero? Mesero { get; set; }
}
