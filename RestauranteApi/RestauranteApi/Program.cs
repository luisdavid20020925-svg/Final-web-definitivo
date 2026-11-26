using RestauranteApi.Middlewares;
using RestauranteApi.Repositories;
using RestauranteApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<IMesaRepository, MesaRepositoryMemoria>();
builder.Services.AddSingleton<IReservaRepository, ReservaRepositoryMemoria>();

builder.Services.AddScoped<IReservaService, ReservaService>();

var app = builder.Build();

app.UseMiddleware<ManejoErroresMiddleware>();

app.MapControllers();

app.Run();
