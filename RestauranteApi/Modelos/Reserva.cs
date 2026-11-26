using System;
using System.Collections.Generic;

namespace RestauranteApi.Modelos;

public partial class Reserva
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public int MesaId { get; set; }

    public DateTime FechaHora { get; set; }

    public int CantidadPersonas { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime? FechaAtencion { get; set; }

    public int? MeseroAtencionId { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Mesa Mesa { get; set; } = null!;

    public virtual Mesero? MeseroAtencion { get; set; }
}
