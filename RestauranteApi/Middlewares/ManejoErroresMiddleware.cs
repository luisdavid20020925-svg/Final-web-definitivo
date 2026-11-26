using Microsoft.EntityFrameworkCore;
using RestauranteApi.Excepciones;

namespace RestauranteApi.Middlewares;

// Captura cualquier excepción lanzada en la API y la convierte en una respuesta JSON
public class ManejoErroresMiddleware
{
    private readonly RequestDelegate siguiente;
    private readonly ILogger<ManejoErroresMiddleware> logger;

    public ManejoErroresMiddleware(RequestDelegate siguiente, ILogger<ManejoErroresMiddleware> logger)
    {
        this.siguiente = siguiente;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await siguiente(contexto);
        }
        catch (ReglaNegocioException ex)
        {
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (CredencialesInvalidasException ex)
        {
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (AccesoDenegadoException ex)
        {
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (RecursoNoEncontradoException ex)
        {
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (ConflictoException ex)
        {
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (DbUpdateException ex)
        {
            // Ej. se violó un índice UNIQUE o una FOREIGN KEY en la base de datos
            logger.LogWarning(ex, "Error al guardar en la base de datos");
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status409Conflict,
                "No se pudo guardar: los datos chocan con registros existentes.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error inesperado");
            await RespuestaError.EscribirAsync(contexto, StatusCodes.Status500InternalServerError,
                "Ocurrió un error inesperado en el servidor.");
        }
    }
}
