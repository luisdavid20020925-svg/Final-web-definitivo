using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Excepciones;
using RestauranteApi.Modelos;
using RestauranteApi.Repositorios;
using RestauranteApi.Seguridad;

namespace RestauranteApi.Servicios;

public class ServicioReservas : IServicioReservas
{
    private readonly IRepositorioReservas reservas;
    private readonly IRepositorioClientes clientes;
    private readonly IRepositorioMesas mesas;

    public ServicioReservas(IRepositorioReservas reservas, IRepositorioClientes clientes, IRepositorioMesas mesas)
    {
        this.reservas = reservas;
        this.clientes = clientes;
        this.mesas = mesas;
    }

    // ---------- Consultas ----------

    public async Task<List<ReservaResponse>> ObtenerTodasAsync()
    {
        List<Reserva> lista = await reservas.ObtenerTodasAsync();
        return lista.Select(ReservaResponse.Desde).ToList();
    }

    public async Task<ReservaResponse> ObtenerPorIdAsync(int id, UsuarioActual usuario)
    {
        Reserva reserva = await BuscarReservaAsync(id);
        ValidarAcceso(reserva, usuario);
        return ReservaResponse.Desde(reserva);
    }

    // CLIENTE: su historial (atendidas, canceladas y próximas)
    public async Task<List<ReservaResponse>> ObtenerHistorialClienteAsync(UsuarioActual usuario)
    {
        List<Reserva> lista = await reservas.ObtenerPorClienteAsync(usuario.ClienteId!.Value);
        return lista.Select(ReservaResponse.Desde).ToList();
    }

    // MESERO: reservas confirmadas de las mesas que tiene asignadas
    public async Task<List<ReservaResponse>> ObtenerAsignadasMeseroAsync(UsuarioActual usuario)
    {
        List<Reserva> lista = await reservas.ObtenerConfirmadasPorMeseroAsync(usuario.MeseroId!.Value);
        return lista.Select(ReservaResponse.Desde).ToList();
    }

    // ---------- Operaciones ----------

    public async Task<ReservaResponse> CrearAsync(CrearReservaRequest peticion, UsuarioActual usuario)
    {
        DateTime fechaHora = peticion.FechaHora!.Value;
        int personas = peticion.CantidadPersonas!.Value;

        ValidarFechaFutura(fechaHora);
        Cliente cliente = await ObtenerClienteQueReservaAsync(peticion, usuario);
        Mesa mesa = await BuscarMesaAsync(peticion.NumeroMesa!.Value);
        ValidarCapacidad(mesa, personas);
        await ValidarMesaLibreAsync(mesa, fechaHora, 0);

        Reserva reserva = new Reserva
        {
            ClienteId = cliente.Id,
            Cliente = cliente,
            MesaId = mesa.Id,
            Mesa = mesa,
            FechaHora = fechaHora,
            CantidadPersonas = personas,
            Estado = EstadosReserva.Confirmada
        };

        await reservas.AgregarAsync(reserva);
        return ReservaResponse.Desde(reserva);
    }

    public async Task<ReservaResponse> ActualizarAsync(int id, ActualizarReservaRequest peticion, UsuarioActual usuario)
    {
        Reserva reserva = await BuscarReservaAsync(id);
        ValidarAcceso(reserva, usuario);
        ValidarQueEsteConfirmada(reserva, "modificar");

        DateTime fechaHora = peticion.FechaHora!.Value;
        int personas = peticion.CantidadPersonas!.Value;

        ValidarFechaFutura(fechaHora);
        ValidarCapacidad(reserva.Mesa, personas);
        await ValidarMesaLibreAsync(reserva.Mesa, fechaHora, reserva.Id);

        reserva.FechaHora = fechaHora;
        reserva.CantidadPersonas = personas;

        await reservas.ActualizarAsync(reserva);
        return ReservaResponse.Desde(reserva);
    }

    // No se borra el registro: queda en el historial como "Cancelada"
    public async Task CancelarAsync(int id, UsuarioActual usuario)
    {
        Reserva reserva = await BuscarReservaAsync(id);
        ValidarAcceso(reserva, usuario);
        ValidarQueEsteConfirmada(reserva, "cancelar");

        reserva.Estado = EstadosReserva.Cancelada;
        await reservas.ActualizarAsync(reserva);
    }

    // MESERO (o ADMIN): registra que el cliente asistió y fue atendido
    public async Task<ReservaResponse> RegistrarAsistenciaAsync(int id, UsuarioActual usuario)
    {
        Reserva reserva = await BuscarReservaAsync(id);
        ValidarAcceso(reserva, usuario);
        ValidarQueEsteConfirmada(reserva, "registrar la asistencia de");

        reserva.Estado = EstadosReserva.Finalizada;
        reserva.FechaAtencion = DateTime.Now;
        reserva.MeseroAtencionId = reserva.Mesa.MeseroId;
        reserva.MeseroAtencion = reserva.Mesa.Mesero;

        await reservas.ActualizarAsync(reserva);
        return ReservaResponse.Desde(reserva);
    }

    // ---------- Validaciones privadas ----------

    // CLIENTE: solo sus reservas. MESERO: solo las de sus mesas. ADMIN: todas.
    private static void ValidarAcceso(Reserva reserva, UsuarioActual usuario)
    {
        if (usuario.EsCliente && reserva.ClienteId != usuario.ClienteId)
        {
            throw new AccesoDenegadoException("Solo puede consultar o modificar sus propias reservas.");
        }

        if (usuario.EsMesero && reserva.Mesa.MeseroId != usuario.MeseroId)
        {
            throw new AccesoDenegadoException("La reserva es de la mesa " + reserva.Mesa.Numero + ", que no tiene asignada.");
        }
    }

    // El CLIENTE reserva para sí mismo (dato del token); el ADMIN indica el DNI del cliente
    private async Task<Cliente> ObtenerClienteQueReservaAsync(CrearReservaRequest peticion, UsuarioActual usuario)
    {
        Cliente? cliente;

        if (usuario.EsCliente)
        {
            cliente = await clientes.ObtenerPorIdAsync(usuario.ClienteId!.Value);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(peticion.ClienteDni))
            {
                throw new ReglaNegocioException("Debe indicar el DNI del cliente (clienteDni).");
            }
            cliente = await clientes.ObtenerPorDniAsync(peticion.ClienteDni);
        }

        if (cliente == null)
        {
            throw new RecursoNoEncontradoException("El cliente debe registrarse antes de reservar.");
        }
        return cliente;
    }

    private async Task<Reserva> BuscarReservaAsync(int id)
    {
        Reserva? reserva = await reservas.ObtenerPorIdAsync(id);
        if (reserva == null)
        {
            throw new RecursoNoEncontradoException("No se encontró la reserva con id " + id + ".");
        }
        return reserva;
    }

    private async Task<Mesa> BuscarMesaAsync(int numeroMesa)
    {
        Mesa? mesa = await mesas.ObtenerPorNumeroAsync(numeroMesa);
        if (mesa == null)
        {
            throw new RecursoNoEncontradoException("La mesa número " + numeroMesa + " no existe.");
        }
        return mesa;
    }

    private static void ValidarFechaFutura(DateTime fechaHora)
    {
        if (fechaHora <= DateTime.Now)
        {
            throw new ReglaNegocioException("La fecha y hora de la reserva deben ser futuras.");
        }
    }

    private static void ValidarCapacidad(Mesa mesa, int personas)
    {
        if (personas > mesa.Capacidad)
        {
            throw new ReglaNegocioException("La mesa " + mesa.Numero + " tiene capacidad para " + mesa.Capacidad + " personas y se pidieron " + personas + ".");
        }
    }

    private static void ValidarQueEsteConfirmada(Reserva reserva, string accion)
    {
        if (reserva.Estado != EstadosReserva.Confirmada)
        {
            throw new ReglaNegocioException("Solo se puede " + accion + " una reserva confirmada. Estado actual: " + reserva.Estado + ".");
        }
    }

    private async Task ValidarMesaLibreAsync(Mesa mesa, DateTime fechaHora, int idReservaActual)
    {
        bool ocupada = await reservas.ExisteCruceAsync(mesa.Id, fechaHora, ReglasNegocio.MinutosEntreReservas, idReservaActual);
        if (ocupada)
        {
            throw new ConflictoException("La mesa " + mesa.Numero + " ya tiene una reserva con menos de 2 horas de diferencia.");
        }
    }
}
