using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApi.Dtos;
using RestauranteApi.Servicios;

namespace RestauranteApi.Controllers;

// Rutas públicas: no necesitan token
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IServicioAuth servicio;

    public AuthController(IServicioAuth servicio)
    {
        this.servicio = servicio;
    }

    // Devuelve el token JWT que se usará en las demás peticiones
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> IniciarSesion(LoginRequest peticion)
    {
        LoginResponse respuesta = await servicio.IniciarSesionAsync(peticion);
        return Ok(respuesta);
    }

    // Un cliente crea su propia cuenta (rol CLIENTE)
    [HttpPost("registro")]
    public async Task<ActionResult<ClienteResponse>> Registrar(RegistroClienteRequest peticion)
    {
        ClienteResponse cliente = await servicio.RegistrarClienteAsync(peticion);
        return StatusCode(StatusCodes.Status201Created, cliente);
    }
}
