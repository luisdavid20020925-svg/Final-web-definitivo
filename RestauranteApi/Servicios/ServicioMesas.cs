using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Excepciones;
using RestauranteApi.Modelos;
using RestauranteApi.Repositorios;

namespace RestauranteApi.Servicios;

public class ServicioMesas : IServicioMesas
{
    private readonly IRepositorioMesas mesas;
    private readonly IRepositorioMeseros meseros;
    private readonly IRepositorioReservas reservas;

    public ServicioMesas(IRepositorioMesas mesas, IRepositorioMeseros meseros, IRepositorioReservas reservas)
    {
        this.mesas = mesas;
        this.meseros = meseros;
        this.reservas = reservas;
    }

    // Sin fecha: todas las mesas. Con fecha: solo las libres a esa hora.
    public async Task<List<MesaResponse>> ListarAsync(DateTime? fechaHora)
    {
        List<Mesa> todas = await mesas.ObtenerTodasAsync();

        if (fechaHora == null)
        {
            return todas.Select(MesaResponse.Desde).ToList();
        }

        List<int> ocupadas = await reservas.ObtenerIdsMesasOcupadasAsync(fechaHora.Value, ReglasNegocio.MinutosEntreReservas);

        return todas
            .Where(m => !ocupadas.Contains(m.Id))
            .Select(MesaResponse.Desde)
            .ToList();
    }

    public async Task<MesaResponse> ObtenerPorNumeroAsync(int numero)
    {
        Mesa mesa = await BuscarMesaAsync(numero);
        return MesaResponse.Desde(mesa);
    }

    public async Task<MesaResponse> CrearAsync(CrearMesaRequest peticion)
    {
        int numero = peticion.Numero!.Value;

        if (await mesas.ObtenerPorNumeroAsync(numero) != null)
        {
            throw new ConflictoException("Ya existe la mesa número " + numero + ".");
        }

        Mesa mesa = new Mesa
        {
            Numero = numero,
            Capacidad = peticion.Capacidad!.Value
        };
        await AsignarMeseroAsync(mesa, peticion.MeseroId);

        await mesas.AgregarAsync(mesa);
        return MesaResponse.Desde(mesa);
    }

    public async Task<MesaResponse> ActualizarAsync(int numero, ActualizarMesaRequest peticion)
    {
        Mesa mesa = await BuscarMesaAsync(numero);

        mesa.Capacidad = peticion.Capacidad!.Value;
        await AsignarMeseroAsync(mesa, peticion.MeseroId);

        await mesas.ActualizarAsync(mesa);
        return MesaResponse.Desde(mesa);
    }

    private async Task AsignarMeseroAsync(Mesa mesa, int? meseroId)
    {
        if (meseroId == null)
        {
            mesa.MeseroId = null;
            mesa.Mesero = null;
            return;
        }

        Mesero? mesero = await meseros.ObtenerPorIdAsync(meseroId.Value);
        if (mesero == null)
        {
            throw new RecursoNoEncontradoException("No existe un mesero con id " + meseroId + ".");
        }

        mesa.MeseroId = mesero.Id;
        mesa.Mesero = mesero;
    }

    private async Task<Mesa> BuscarMesaAsync(int numero)
    {
        Mesa? mesa = await mesas.ObtenerPorNumeroAsync(numero);
        if (mesa == null)
        {
            throw new RecursoNoEncontradoException("La mesa número " + numero + " no existe.");
        }
        return mesa;
    }
}
