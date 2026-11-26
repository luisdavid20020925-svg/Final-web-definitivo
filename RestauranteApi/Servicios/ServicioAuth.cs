using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Excepciones;
using RestauranteApi.Modelos;
using RestauranteApi.Repositorios;
using RestauranteApi.Seguridad;

namespace RestauranteApi.Servicios;

public class ServicioAuth : IServicioAuth
{
    private readonly IRepositorioUsuarios usuarios;
    private readonly IRepositorioClientes clientes;
    private readonly IServicioToken servicioToken;

    public ServicioAuth(IRepositorioUsuarios usuarios, IRepositorioClientes clientes, IServicioToken servicioToken)
    {
        this.usuarios = usuarios;
        this.clientes = clientes;
        this.servicioToken = servicioToken;
    }

    public async Task<LoginResponse> IniciarSesionAsync(LoginRequest peticion)
    {
        string correo = peticion.Correo.Trim().ToLower();
        Usuario? usuario = await usuarios.ObtenerPorCorreoAsync(correo);

        // Mismo mensaje en ambos casos para no revelar qué correos existen
        if (usuario == null || !Claves.Verificar(peticion.Clave, usuario.ClaveHash))
        {
            throw new CredencialesInvalidasException("Correo o clave incorrectos.");
        }

        return servicioToken.GenerarToken(usuario);
    }

    public async Task<ClienteResponse> RegistrarClienteAsync(RegistroClienteRequest peticion)
    {
        string correo = peticion.Correo.Trim().ToLower();

        if (await usuarios.ExisteCorreoAsync(correo))
        {
            throw new ConflictoException("Ya existe una cuenta con ese correo.");
        }

        // Si el ADMIN ya había registrado al cliente, solo se le crea la cuenta
        Cliente? cliente = await clientes.ObtenerPorDniAsync(peticion.Dni);
        if (cliente == null)
        {
            cliente = new Cliente
            {
                Dni = peticion.Dni,
                NombreCompleto = peticion.NombreCompleto.Trim(),
                Telefono = peticion.Telefono.Trim(),
                FechaRegistro = DateTime.Now
            };
        }
        else if (await usuarios.ExisteParaClienteAsync(cliente.Id))
        {
            throw new ConflictoException("Ya existe una cuenta registrada con ese DNI.");
        }

        Usuario usuario = new Usuario
        {
            Correo = correo,
            ClaveHash = Claves.Encriptar(peticion.Clave),
            Rol = Roles.Cliente,
            Cliente = cliente
        };

        await usuarios.AgregarAsync(usuario);
        return ClienteResponse.Desde(cliente);
    }
}
