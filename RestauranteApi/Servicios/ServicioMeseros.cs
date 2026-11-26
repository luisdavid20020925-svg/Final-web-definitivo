using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Excepciones;
using RestauranteApi.Modelos;
using RestauranteApi.Repositorios;
using RestauranteApi.Seguridad;

namespace RestauranteApi.Servicios;

public class ServicioMeseros : IServicioMeseros
{
    private readonly IRepositorioMeseros meseros;
    private readonly IRepositorioUsuarios usuarios;

    public ServicioMeseros(IRepositorioMeseros meseros, IRepositorioUsuarios usuarios)
    {
        this.meseros = meseros;
        this.usuarios = usuarios;
    }

    public async Task<List<MeseroResponse>> ObtenerTodosAsync()
    {
        List<Mesero> lista = await meseros.ObtenerTodosAsync();
        return lista.Select(MeseroResponse.Desde).ToList();
    }

    public async Task<MeseroResponse> ObtenerPorIdAsync(int id)
    {
        Mesero mesero = await BuscarMeseroAsync(id);
        return MeseroResponse.Desde(mesero);
    }

    public async Task<MeseroResponse> CrearAsync(CrearMeseroRequest peticion)
    {
        string correo = peticion.Correo.Trim().ToLower();

        if (await meseros.ExisteDniAsync(peticion.Dni))
        {
            throw new ConflictoException("Ya existe un mesero con ese DNI.");
        }
        if (await usuarios.ExisteCorreoAsync(correo))
        {
            throw new ConflictoException("Ya existe una cuenta con ese correo.");
        }

        Mesero mesero = new Mesero
        {
            Dni = peticion.Dni,
            NombreCompleto = peticion.NombreCompleto.Trim(),
            Telefono = peticion.Telefono.Trim()
        };

        // El mesero y su usuario se guardan juntos
        mesero.Usuarios.Add(new Usuario
        {
            Correo = correo,
            ClaveHash = Claves.Encriptar(peticion.Clave),
            Rol = Roles.Mesero
        });

        await meseros.AgregarAsync(mesero);
        return MeseroResponse.Desde(mesero);
    }

    public async Task<MeseroResponse> ActualizarAsync(int id, ActualizarMeseroRequest peticion)
    {
        Mesero mesero = await BuscarMeseroAsync(id);

        mesero.NombreCompleto = peticion.NombreCompleto.Trim();
        mesero.Telefono = peticion.Telefono.Trim();

        await meseros.ActualizarAsync(mesero);
        return MeseroResponse.Desde(mesero);
    }

    private async Task<Mesero> BuscarMeseroAsync(int id)
    {
        Mesero? mesero = await meseros.ObtenerPorIdAsync(id);
        if (mesero == null)
        {
            throw new RecursoNoEncontradoException("No existe un mesero con id " + id + ".");
        }
        return mesero;
    }
}
