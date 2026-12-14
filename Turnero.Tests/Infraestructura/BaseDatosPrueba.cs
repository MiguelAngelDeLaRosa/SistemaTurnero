using Mapster;
using MapsterMapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Mapper;
using Turnero.Modelo;
using Turnero.Modelo.Repositorios;
using Turnero.Servicios.Negocio;

namespace Turnero.Tests.Infraestructura
{
    /// <summary>
    /// Base de datos SQLite en memoria con el modelo real de TurneroContext y los datos mínimos
    /// para operar turnos (un tipo de servicio y una estación libre).
    /// </summary>
    public sealed class BaseDatosPrueba : IDisposable
    {
        // La BD en memoria vive solo mientras esta conexión siga abierta
        private readonly SqliteConnection Conexion;
        private readonly IMapper Mapper;

        public int IdTipoServicio { get; }
        public int IdEstacion { get; }
        // Segunda estación para probar que una estación no opera el turno que llamó otra
        public int IdOtraEstacion { get; }

        public BaseDatosPrueba()
        {
            Conexion = new SqliteConnection("DataSource=:memory:");
            Conexion.Open();

            // Misma configuración de Mapster que Program.cs
            var MapsterConfig = new TypeAdapterConfig();
            MapsterConfig.Scan(typeof(MapConfig).Assembly);
            MapsterConfig.Compile();
            Mapper = new MapsterMapper.Mapper(MapsterConfig);

            using var Contexto = CrearContexto();
            // EnsureCreated también inserta el catálogo de Estados (HasData)
            Contexto.Database.EnsureCreated();

            var TipoServicio = new TipoServicio { NombreServicio = "Caja", Siglas = "CAJ" };
            var Estacion = new Estacion { NombreEstacion = "Ventanilla 1" };
            var OtraEstacion = new Estacion { NombreEstacion = "Ventanilla 2" };
            Contexto.AddRange(TipoServicio, Estacion, OtraEstacion);
            Contexto.SaveChanges();

            IdTipoServicio = TipoServicio.IdTipoServicio;
            IdEstacion = Estacion.IdEstacion;
            IdOtraEstacion = OtraEstacion.IdEstacion;
        }

        /// <summary>
        /// Contexto nuevo sobre la misma BD. Cada paso de una prueba usa el suyo, igual que cada
        /// petición HTTP recibe un contexto scoped; reutilizarlo dejaría rastreado el turno del
        /// paso anterior y Update() fallaría por tener dos instancias con la misma clave.
        /// </summary>
        public TurneroContext CrearContexto()
            => new(new DbContextOptionsBuilder<TurneroContext>().UseSqlite(Conexion).Options);

        public TurnoService CrearTurnoService(TurneroContext Contexto)
        {
            var TurnoRepository = new TurnoRepository(Contexto);
            return new TurnoService(TurnoRepository, TurnoRepository, new TipoServicioRepository(Contexto), Mapper);
        }

        public EstacionService CrearEstacionService(TurneroContext Contexto)
        {
            var TurnoRepository = new TurnoRepository(Contexto);
            var EstacionRepository = new EstacionRepository(Contexto);
            return new EstacionService(TurnoRepository, TurnoRepository, EstacionRepository, EstacionRepository, Mapper);
        }

        /// <summary>Turno asignado actualmente a la estación de prueba (null = libre).</summary>
        public async Task<int?> ObtenerTurnoActualDeEstacionAsync()
        {
            using var Contexto = CrearContexto();
            var Resultado = await CrearEstacionService(Contexto).ObtenerEstacionPorId(IdEstacion);
            return Resultado.Value!.IdTurnoActual;
        }

        public void Dispose() => Conexion.Dispose();
    }
}
