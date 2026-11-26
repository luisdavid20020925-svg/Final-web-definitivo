using System;
using System.Collections.Generic;

namespace RestauranteApi.Modelos;

public partial class Mesa
{
    public int Id { get; set; }

    public int Numero { get; set; }

    public int Capacidad { get; set; }

    public int? MeseroId { get; set; }

    public virtual Mesero? Mesero { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
