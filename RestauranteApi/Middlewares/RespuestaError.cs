namespace RestauranteApi.Middlewares;

// Formato único para TODOS los errores de la API:
// { "estado": 404, "mensaje": "...", "errores": [ ... ] }
public static class RespuestaError
{
    public static object Crear(int estado, string mensaje, List<string>? errores = null)
    {
        if (errores == null)
        {
            return new { estado, mensaje };
        }
        return new { estado, mensaje, errores };
    }

    public static async Task EscribirAsync(HttpContext contexto, int estado, string mensaje)
    {
        contexto.Response.Clear();
        contexto.Response.StatusCode = estado;
        await contexto.Response.WriteAsJsonAsync(Crear(estado, mensaje));
    }
}
