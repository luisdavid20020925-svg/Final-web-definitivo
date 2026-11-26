using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Servicios;

namespace RestauranteApi.Controllers;

[ApiController]
[Route("api/mesas")]
[Authorize]
public class MesasController : ControllerBase
{
    private readonly IServicioMesas servicio;

    public MesasController(IServicioMesas servicio)
    {
        this.servicio = servicio;
    }

    // Cualquier usuario con sesión. Con ?fechaHora=... devuelve solo las mesas libres.
    [HttpGet]
    public async Task<ActionResult<List<MesaResponse>>> Listar([FromQuery] DateTime? fechaHora)
    {
        return Ok(await servicio.ListarAsync(fechaHora));
    }

    [HttpGet("{numero:int}")]
    public async Task<ActionResult<MesaResponse>> ObtenerPorNumero(int numero)
    {
        return Ok(await servicio.ObtenerPorNumeroAsync(numero));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MesaResponse>> Crear(CrearMesaRequest peticion)
    {
        MesaResponse nueva = await servicio.CrearAsync(peticion);
        return CreatedAtAction(nameof(ObtenerPorNumero), new { numero = nueva.Numero }, nueva);
    }

    // Cambia la capacidad o el mesero asignado
    [HttpPut("{numero:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MesaResponse>> Actualizar(int numero, ActualizarMesaRequest peticion)
    {
        return Ok(await servicio.ActualizarAsync(numero, peticion));
    }
}
