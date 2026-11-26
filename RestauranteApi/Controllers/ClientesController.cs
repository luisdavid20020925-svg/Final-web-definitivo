using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Servicios;

namespace RestauranteApi.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IServicioClientes servicio;

    public ClientesController(IServicioClientes servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<ClienteResponse>>> ObtenerTodos()
    {
        return Ok(await servicio.ObtenerTodosAsync());
    }

    // El MESERO también puede consultar a un cliente (ej. al atender su reserva)
    [HttpGet("{dni}")]
    [Authorize(Roles = Roles.AdminOMesero)]
    public async Task<ActionResult<ClienteResponse>> ObtenerPorDni(string dni)
    {
        return Ok(await servicio.ObtenerPorDniAsync(dni));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ClienteResponse>> Crear(CrearClienteRequest peticion)
    {
        ClienteResponse nuevo = await servicio.CrearAsync(peticion);
        return CreatedAtAction(nameof(ObtenerPorDni), new { dni = nuevo.Dni }, nuevo);
    }

    [HttpPut("{dni}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ClienteResponse>> Actualizar(string dni, ActualizarClienteRequest peticion)
    {
        return Ok(await servicio.ActualizarAsync(dni, peticion));
    }

    [HttpDelete("{dni}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Eliminar(string dni)
    {
        await servicio.EliminarAsync(dni);
        return NoContent();
    }
}
