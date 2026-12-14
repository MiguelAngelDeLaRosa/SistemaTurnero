using System.Net;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Turnero.Mapper;
using Turnero.Modelo;
using Turnero.Modelo.Interfaces;
using Turnero.Modelo.Repositorios;
using Turnero.DTOs;
using Turnero.Hubs;
using Turnero.Servicios.Interfaces;
using Turnero.Servicios.Negocio;
using Turnero.Utils;

// Carga las variables del archivo .env (ej. ConnectionStrings__TurneroConnection)
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<TurneroContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TurneroConnection")));

// Repositorios: cada uno expone una interfaz de lectura y otra de escritura
builder.Services.AddScoped<ITurnoReadRepository, TurnoRepository>();
builder.Services.AddScoped<ITurnoWriteRepository, TurnoRepository>();
builder.Services.AddScoped<ITipoServicioReadRepository, TipoServicioRepository>();
builder.Services.AddScoped<ITipoServicioWriteRepository, TipoServicioRepository>();
builder.Services.AddScoped<IEstacionReadRepository, EstacionRepository>();
builder.Services.AddScoped<IEstacionWriteRepository, EstacionRepository>();

// Mapeos entidad <-> DTO (Mapster): carga las clases IRegister del proyecto (Mapper/MapConfig.cs),
// las compila al iniciar para detectar errores de configuración temprano y registra IMapper
var MapsterConfig = new TypeAdapterConfig();
MapsterConfig.Scan(typeof(MapConfig).Assembly);
MapsterConfig.Compile();
builder.Services.AddSingleton(MapsterConfig);
builder.Services.AddSingleton<IMapper>(new Mapper(MapsterConfig));

// Servicios (reglas de negocio)
builder.Services.AddScoped<IWriteTurnoService<TurnoDto, TurnoInsertDto>, TurnoService>();
builder.Services.AddScoped<IReadTurnoService<TurnoDto>, TurnoService>();
builder.Services.AddScoped<IWriteEstacionService, EstacionService>();
builder.Services.AddScoped<IReadEstacionService<EstacionDto>, EstacionService>();
builder.Services.AddScoped<IReadTipoServicioService<TipoServicioDto>, TipoServicioService>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(Opciones =>
    {
        // [ApiController] responde solo los datos inválidos con ProblemDetails; se reemplaza
        // para que también lleguen con el formato Respuesta, con los errores por campo en Value
        Opciones.InvalidModelStateResponseFactory = Contexto =>
        {
            var Errores = Contexto.ModelState
                .Where(Campo => Campo.Value!.Errors.Count > 0)
                .ToDictionary(Campo => Campo.Key,
                              Campo => Campo.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return new BadRequestObjectResult(
                Respuesta.Fallo("Datos inválidos", HttpStatusCode.BadRequest, Errores));
        };
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Avisos en tiempo real a las pantallas (Turnero.Web) cuando cambia un turno
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Interfaz para probar los endpoints en /scalar; lee el documento de MapOpenApi.
    // Solo en desarrollo para no exponer la documentación de la API en producción
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHub<TurnosHub>(TurnosHub.Ruta);

app.Run();
