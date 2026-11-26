using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Seguridad;
using RestauranteApi.Servicios;

namespace RestauranteApi.Controllers;

[ApiController]
[Route("api/reservas")]
[Authorize]
public class ReservasController : ControllerBase
{
    private readonly IServicioReservas servicio;

    public ReservasController(IServicioReservas servicio)
    {
        this.servicio = servicio;
    }

    // Datos del usuario logueado (rol, cliente o mesero) leídos del token
    private UsuarioActual ObtenerUsuario()
    {
        return UsuarioActual.DesdeClaims(User);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<ReservaResponse>>> ObtenerTodas()
    {
        return Ok(await servicio.ObtenerTodasAsync());
    }

    // CLIENTE: historial de sus reservas
    [HttpGet("mis-reservas")]
    [Authorize(Roles = Roles.Cliente)]
    public async Task<ActionResult<List<ReservaResponse>>> MisReservas()
    {
        return Ok(await servicio.ObtenerHistorialClienteAsync(ObtenerUsuario()));
    }

    // MESERO: reservas pendientes de las mesas que atiende (sus clientes asignados)
    [HttpGet("asignadas")]
    [Authorize(Roles = Roles.Mesero)]
    public async Task<ActionResult<List<ReservaResponse>>> Asignadas()
    {
        return Ok(await servicio.ObtenerAsignadasMeseroAsync(ObtenerUsuario()));
    }

    // Todos los roles; el servicio revisa que la reserva le corresponda
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaResponse>> ObtenerPorId(int id)
    {
        return Ok(await servicio.ObtenerPorIdAsync(id, ObtenerUsuario()));
    }

    [HttpPost]
    [Authorize(Roles = Roles.AdminOCliente)]
    public async Task<ActionResult<ReservaResponse>> Crear(CrearReservaRequest peticion)
    {
        ReservaResponse nueva = await servicio.CrearAsync(peticion, ObtenerUsuario());
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.AdminOCliente)]
    public async Task<ActionResult<ReservaResponse>> Actualizar(int id, ActualizarReservaRequest peticion)
    {
        return Ok(await servicio.ActualizarAsync(id, peticion, ObtenerUsuario()));
    }

    // Cancela la reserva (cambia su estado a "Cancelada")
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.AdminOCliente)]
    public async Task<IActionResult> Cancelar(int id)
    {
        await servicio.CancelarAsync(id, ObtenerUsuario());
        return NoContent();
    }

    // MESERO registra que el cliente asistió (estado "Finalizada")
    [HttpPatch("{id:int}/asistencia")]
    [Authorize(Roles = Roles.AdminOMesero)]
    public async Task<ActionResult<ReservaResponse>> RegistrarAsistencia(int id)
    {
        return Ok(await servicio.RegistrarAsistenciaAsync(id, ObtenerUsuario()));
    }
}
