using Microsoft.EntityFrameworkCore;
using Turnero.Modelo;

// Carga las variables del archivo .env (ej. ConnectionStrings__TurneroConnection)
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<TurneroContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TurneroConnection")));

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
