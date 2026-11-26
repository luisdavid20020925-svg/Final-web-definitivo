using RestauranteApi.Dtos;
using RestauranteApi.Excepciones;
using RestauranteApi.Modelos;
using RestauranteApi.Repositorios;

namespace RestauranteApi.Servicios;

public class ServicioClientes : IServicioClientes
{
    private readonly IRepositorioClientes clientes;

    public ServicioClientes(IRepositorioClientes clientes)
    {
        this.clientes = clientes;
    }

    public async Task<List<ClienteResponse>> ObtenerTodosAsync()
    {
        List<Cliente> lista = await clientes.ObtenerTodosAsync();
        return lista.Select(ClienteResponse.Desde).ToList();
    }

    public async Task<ClienteResponse> ObtenerPorDniAsync(string dni)
    {
        Cliente cliente = await BuscarClienteAsync(dni);
        return ClienteResponse.Desde(cliente);
    }

    public async Task<ClienteResponse> CrearAsync(CrearClienteRequest peticion)
    {
        if (await clientes.ObtenerPorDniAsync(peticion.Dni) != null)
        {
            throw new ConflictoException("Ya existe un cliente con ese DNI.");
        }

        Cliente cliente = new Cliente
        {
            Dni = peticion.Dni,
            NombreCompleto = peticion.NombreCompleto.Trim(),
            Telefono = peticion.Telefono.Trim(),
            FechaRegistro = DateTime.Now
        };

        await clientes.AgregarAsync(cliente);
        return ClienteResponse.Desde(cliente);
    }

    public async Task<ClienteResponse> ActualizarAsync(string dni, ActualizarClienteRequest peticion)
    {
        Cliente cliente = await BuscarClienteAsync(dni);

        cliente.NombreCompleto = peticion.NombreCompleto.Trim();
        cliente.Telefono = peticion.Telefono.Trim();

        await clientes.ActualizarAsync(cliente);
        return ClienteResponse.Desde(cliente);
    }

    public async Task EliminarAsync(string dni)
    {
        Cliente cliente = await BuscarClienteAsync(dni);

        if (await clientes.TieneReservasAsync(cliente.Id))
        {
            throw new ConflictoException("No se puede eliminar un cliente que tiene reservas.");
        }

        // Su cuenta de usuario (si tiene) se elimina en cascada desde la base de datos
        await clientes.EliminarAsync(cliente);
    }

    private async Task<Cliente> BuscarClienteAsync(string dni)
    {
        Cliente? cliente = await clientes.ObtenerPorDniAsync(dni);
        if (cliente == null)
        {
            throw new RecursoNoEncontradoException("No existe un cliente con el DNI " + dni + ".");
        }
        return cliente;
    }
}
