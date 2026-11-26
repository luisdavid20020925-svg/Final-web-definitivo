using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteApi.Constantes;
using RestauranteApi.Dtos;
using RestauranteApi.Servicios;

namespace RestauranteApi.Controllers;

// Solo el ADMIN gestiona meseros
[ApiController]
[Route("api/meseros")]
[Authorize(Roles = Roles.Admin)]
public class MeserosController : ControllerBase
{
    private readonly IServicioMeseros servicio;

    public MeserosController(IServicioMeseros servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<List<MeseroResponse>>> ObtenerTodos()
    {
        return Ok(await servicio.ObtenerTodosAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MeseroResponse>> ObtenerPorId(int id)
    {
        return Ok(await servicio.ObtenerPorIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<MeseroResponse>> Crear(CrearMeseroRequest peticion)
    {
        MeseroResponse nuevo = await servicio.CrearAsync(peticion);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevo.Id }, nuevo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MeseroResponse>> Actualizar(int id, ActualizarMeseroRequest peticion)
    {
        return Ok(await servicio.ActualizarAsync(id, peticion));
    }
}
