using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Turnero.Mapper;
using Turnero.Modelo;
using Turnero.Modelo.Interfaces;
using Turnero.Modelo.Repositorios;
using Turnero.DTOs;
using Turnero.Servicios.Interfaces;
using Turnero.Servicios.Negocio;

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
builder.Services.AddScoped<IReadTipoServicioService<TipoServicioDto>, TipoServicioService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
