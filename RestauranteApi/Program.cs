using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestauranteApi.Datos;
using RestauranteApi.Middlewares;
using RestauranteApi.Repositorios;
using RestauranteApi.Seguridad;
using RestauranteApi.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Controladores + errores de validación con nuestro formato ----------
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            List<string> errores = contexto.ModelState.Values
                .SelectMany(valor => valor.Errors)
                .Select(error => error.ErrorMessage)
                .ToList();

            return new BadRequestObjectResult(
                RespuestaError.Crear(400, "Los datos enviados no son válidos.", errores));
        };
    });

// ---------- 2. Base de datos (Entity Framework Core + SQLite) ----------
builder.Services.AddDbContext<RestauranteDbContext>(opciones =>
    opciones.UseSqlite(builder.Configuration.GetConnectionString("RestauranteDB")));

// ---------- 3. Seguridad con JWT ----------
IConfigurationSection seccionJwt = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtOpciones>(seccionJwt);
JwtOpciones jwt = seccionJwt.Get<JwtOpciones>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false; // usar los nombres de claims tal como están en el token
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Emisor,
            ValidateAudience = true,
            ValidAudience = jwt.Audiencia,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Clave)),
            RoleClaimType = NombresClaims.Rol,
            NameClaimType = NombresClaims.Correo
        };

        // Respuestas 401 y 403 con el mismo formato JSON que el resto de errores
        opciones.Events = new JwtBearerEvents
        {
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                await RespuestaError.EscribirAsync(contexto.HttpContext, StatusCodes.Status401Unauthorized,
                    "Debe iniciar sesión: envíe un token válido en el encabezado Authorization.");
            },
            OnForbidden = async contexto =>
            {
                await RespuestaError.EscribirAsync(contexto.HttpContext, StatusCodes.Status403Forbidden,
                    "Su rol no tiene permiso para realizar esta acción.");
            }
        };
    });

builder.Services.AddAuthorization();

// ---------- 4. Inyección de dependencias (Scoped = una instancia por petición) ----------
builder.Services.AddScoped<IServicioToken, ServicioToken>();

builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioMeseros, RepositorioMeseros>();
builder.Services.AddScoped<IRepositorioMesas, RepositorioMesas>();
builder.Services.AddScoped<IRepositorioReservas, RepositorioReservas>();

builder.Services.AddScoped<IServicioAuth, ServicioAuth>();
builder.Services.AddScoped<IServicioClientes, ServicioClientes>();
builder.Services.AddScoped<IServicioMeseros, ServicioMeseros>();
builder.Services.AddScoped<IServicioMesas, ServicioMesas>();
builder.Services.AddScoped<IServicioReservas, ServicioReservas>();

var app = builder.Build();

await using (AsyncServiceScope alcance = app.Services.CreateAsyncScope())
{
    RestauranteDbContext contexto = alcance.ServiceProvider.GetRequiredService<RestauranteDbContext>();
    await contexto.Database.EnsureCreatedAsync();
    await InicializadorBaseDatos.InicializarAsync(contexto);
}

// ---------- 5. Pipeline: el orden importa ----------
app.UseMiddleware<ManejoErroresMiddleware>(); // primero, para capturar errores de todo lo demás
app.UseAuthentication();                       // ¿quién es? (lee el token)
app.UseAuthorization();                        // ¿puede hacerlo? (revisa el rol)
app.MapControllers();

app.Run();
