using Microsoft.EntityFrameworkCore;
using RestauranteApi.Constantes;
using RestauranteApi.Modelos;

namespace RestauranteApi.Datos;

public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(RestauranteDbContext contexto)
    {
        if (await contexto.Usuarios.AnyAsync())
        {
            return;
        }

        Mesero carlos = new Mesero()
        {
            Dni = "70000001",
            NombreCompleto = "Carlos Ramírez",
            Telefono = "911111111"
        };
        Mesero lucia = new Mesero()
        {
            Dni = "70000002",
            NombreCompleto = "Lucía Torres",
            Telefono = "922222222"
        };
        Cliente juan = new Cliente()
        {
            Dni = "12345678",
            NombreCompleto = "Juan Pérez",
            Telefono = "987654321",
            FechaRegistro = DateTime.Now
        };

        Mesa mesa1 = new Mesa() { Numero = 1, Capacidad = 2, Mesero = carlos };
        Mesa mesa2 = new Mesa() { Numero = 2, Capacidad = 4, Mesero = carlos };
        Mesa mesa3 = new Mesa() { Numero = 3, Capacidad = 4, Mesero = carlos };
        Mesa mesa4 = new Mesa() { Numero = 4, Capacidad = 6, Mesero = lucia };
        Mesa mesa5 = new Mesa() { Numero = 5, Capacidad = 8, Mesero = lucia };

        Usuario[] usuarios = new Usuario[]
        {
            new Usuario()
            {
                Correo = "admin@restaurante.com",
                ClaveHash = "$2a$11$pEba0QoCuX5aDzAhZHz76uovj./YUsi7Lnb.0b7EPnnk5BFjBNRtm",
                Rol = Roles.Admin
            },
            new Usuario()
            {
                Correo = "carlos@restaurante.com",
                ClaveHash = "$2a$11$OCUcsYjSXD9h9RFhNlbrVewAqo2vj/Ema5y/q5BoG3NcS5P19D.8a",
                Rol = Roles.Mesero,
                Mesero = carlos
            },
            new Usuario()
            {
                Correo = "lucia@restaurante.com",
                ClaveHash = "$2a$11$OCUcsYjSXD9h9RFhNlbrVewAqo2vj/Ema5y/q5BoG3NcS5P19D.8a",
                Rol = Roles.Mesero,
                Mesero = lucia
            },
            new Usuario()
            {
                Correo = "juan@correo.com",
                ClaveHash = "$2a$11$OhceKZzxCKQ1//P5QwwxTuE.LlWcVLkVsPvi6z8tiUjsPLKJw8G.a",
                Rol = Roles.Cliente,
                Cliente = juan
            }
        };

        DateTime fechaPasada = DateTime.Today.AddDays(-7).AddHours(20);
        DateTime fechaFutura = DateTime.Today.AddDays(7).AddHours(21);
        Reserva[] reservas = new Reserva[]
        {
            new Reserva()
            {
                Cliente = juan,
                Mesa = mesa2,
                FechaHora = fechaPasada,
                CantidadPersonas = 3,
                Estado = EstadosReserva.Finalizada,
                FechaAtencion = fechaPasada.AddMinutes(5),
                MeseroAtencion = carlos
            },
            new Reserva()
            {
                Cliente = juan,
                Mesa = mesa4,
                FechaHora = fechaFutura,
                CantidadPersonas = 5,
                Estado = EstadosReserva.Confirmada
            }
        };

        contexto.Meseros.AddRange(carlos, lucia);
        contexto.Clientes.Add(juan);
        contexto.Mesas.AddRange(mesa1, mesa2, mesa3, mesa4, mesa5);
        contexto.Usuarios.AddRange(usuarios);
        contexto.Reservas.AddRange(reservas);
        await contexto.SaveChangesAsync();
    }
}
