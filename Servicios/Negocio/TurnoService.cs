using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Turnero.DTOs;
using Turnero.Entidades;
using Turnero.Enums;
using Turnero.Modelo.Interfaces;
using Turnero.Servicios.Interfaces;
using Turnero.Utils;

namespace Turnero.Servicios.Negocio
{
    /// <summary>
    /// Reglas de negocio de los turnos. Trabaja con entidades internamente (a través de
    /// los repositorios) pero hacia afuera solo devuelve DTOs envueltos en un Result.
    /// </summary>
    public class TurnoService : IWriteTurnoService<TurnoDto, TurnoInsertDto>, IReadTurnoService<TurnoDto>
    {
        // Intentos para guardar si otro turno tomó el mismo consecutivo al mismo tiempo; es mayor
        // porque todos los tipos de servicio compiten por el mismo número (una sola cola)
        private const int MaximoIntentos = 5;

        private readonly ITurnoWriteRepository WriteTurnoRepository;
        private readonly ITurnoReadRepository ReadTurnoRepository;
        private readonly ITipoServicioReadRepository TipoServicioReadRepository;

        // Convierte entre entidades y DTOs según la configuración de Mapper/MapConfig.cs
        private readonly IMapper Mapper;

        public TurnoService(ITurnoWriteRepository WriteTurnoRepository, ITurnoReadRepository ReadTurnoRepository,
                            ITipoServicioReadRepository TipoServicioReadRepository, IMapper Mapper)
        {
            this.WriteTurnoRepository = WriteTurnoRepository;
            this.ReadTurnoRepository = ReadTurnoRepository;
            this.TipoServicioReadRepository = TipoServicioReadRepository;
            this.Mapper = Mapper;
        }

        /// <summary>
        /// Crea un turno nuevo para el tipo de servicio indicado, con número
        /// "SIGLAS-000". El consecutivo es único por día para todos los tipos de servicio (una sola cola).
        /// </summary>
        public async Task<Result<TurnoDto>> TomarTurno(TurnoInsertDto TurnoInsertDto)
        {
            // 1. El tipo de servicio debe existir: de él se toman las siglas del número de turno
            var TipoServicio = await TipoServicioReadRepository.GetByIdAsync(TurnoInsertDto.IdTipoServicio);
            if (TipoServicio is null)
                return Result<TurnoDto>.Failure("El tipo de servicio no existe", TipoError.Validacion);

            // 2. Crear la entidad a partir del DTO (copia IdTipoServicio) y completar los datos
            //    iniciales: empieza esperando, con la fecha/hora de emisión (UTC) y el día local
            //    al que pertenece (agrupa el consecutivo)
            var Turno = Mapper.Map<Turno>(TurnoInsertDto);
            Turno.NumeroEstatus = TurnoStatus.Esperando;
            Turno.FechaEmision = DateTime.UtcNow;
            Turno.FechaTurno = ObtenerDiaActual();

            // 3. Registrar el turno en el contexto (todavía no se guarda en la BD)
            WriteTurnoRepository.Add(Turno);

            // 4. Calcular consecutivo y guardar. Si dos turnos se crean al mismo
            //    tiempo, ambos pueden calcular el mismo consecutivo; el índice único de la BD rechaza
            //    el segundo y aquí se recalcula y se vuelve a intentar.
            for (int Intento = 1; Intento <= MaximoIntentos; Intento++)
            {
                await AsignarConsecutivoAsync(Turno, TipoServicio.Siglas);

                try
                {
                    await WriteTurnoRepository.SaveChangesAsync();

                    // Se relee para que el DTO incluya NombreServicio y Estatus, que vienen de
                    // las navegaciones que la entidad recién insertada no tiene cargadas
                    var TurnoGuardado = await ReadTurnoRepository.GetByIdAsync(Turno.IdTurno);
                    return Result<TurnoDto>.Success(Mapper.Map<TurnoDto>(TurnoGuardado ?? Turno));
                }
                catch (DbUpdateException Ex) when (EsConsecutivoDuplicado(Ex) && Intento < MaximoIntentos)
                {
                    // Otro turno ganó ese consecutivo: se repite el ciclo con el siguiente número
                }
                catch (DbUpdateException Ex) when (EsConsecutivoDuplicado(Ex))
                {
                    // Se agotaron los intentos
                    return Result<TurnoDto>.Failure("No se pudo generar el número de turno, intente de nuevo", TipoError.Conflicto);
                }
            }

            // No se llega aquí: el ciclo siempre regresa (éxito o fallo) en el último intento
            return Result<TurnoDto>.Failure("No se pudo generar el número de turno, intente de nuevo", TipoError.Conflicto);
        }

        /// <summary>
        /// Asigna al turno el siguiente consecutivo del día (compartido por todos los tipos de servicio)
        /// y arma el número visible (ej. "CAJ-005").
        /// </summary>
        private async Task AsignarConsecutivoAsync(Turno Turno, string Siglas)
        {
            var UltimoTurno = await ReadTurnoRepository.ObtenerUltimoTurnoDelDiaAsync(Turno.FechaTurno);

            // Si es el primer turno del día no hay "último" y se empieza en 1
            Turno.Consecutivo = (UltimoTurno?.Consecutivo ?? 0) + 1;
            // En mayúsculas para que coincida con la búsqueda por número, que normaliza la entrada
            Turno.NumeroTurno = $"{Siglas.ToUpperInvariant()}-{Turno.Consecutivo:000}";
        }

        /// <summary>
        /// Indica si el error al guardar fue por violar el índice único
        /// (FechaTurno, Consecutivo), es decir, un consecutivo repetido.
        /// </summary>
        private static bool EsConsecutivoDuplicado(DbUpdateException Ex)
            => Ex.InnerException is PostgresException PgEx
               && PgEx.SqlState == PostgresErrorCodes.UniqueViolation;

        /// <summary>
        /// Día local al que pertenecen los turnos (FechaTurno). Centralizado para que la creación
        /// y las consultas usen el mismo criterio de "hoy".
        /// </summary>
        private static DateOnly ObtenerDiaActual() => DateOnly.FromDateTime(DateTime.Now);

        /// <summary>Obtiene un turno por su Id.</summary>
        public async Task<Result<TurnoDto>> ObtenerTurnoPorId(int IdTurno)
        {
            var Turno = await ReadTurnoRepository.GetByIdAsync(IdTurno);
            return Turno is null
                ? Result<TurnoDto>.Failure("El turno no existe", TipoError.NoEncontrado)
                : Result<TurnoDto>.Success(Mapper.Map<TurnoDto>(Turno));
        }

        /// <summary>Turno por su número (ej. "CAJ-005") en la fecha indicada (hoy si es null).</summary>
        public async Task<Result<TurnoDto>> ObtenerTurnoPorNumero(string NumeroTurno, DateOnly? Fecha = null)
        {
            if (string.IsNullOrWhiteSpace(NumeroTurno))
                return Result<TurnoDto>.Failure("El número de turno es obligatorio", TipoError.Validacion);

            // Se normaliza porque el cliente puede escribirlo con espacios o en minúsculas
            var Turno = await ReadTurnoRepository.ObtenerPorNumeroTurnoAsync(
                NumeroTurno.Trim().ToUpperInvariant(), Fecha ?? ObtenerDiaActual());

            return Turno is null
                ? Result<TurnoDto>.Failure("El turno no existe", TipoError.NoEncontrado)
                : Result<TurnoDto>.Success(Mapper.Map<TurnoDto>(Turno));
        }

        /// <summary>Turnos de un tipo de servicio en la fecha indicada (hoy si es null).</summary>
        public async Task<Result<IEnumerable<TurnoDto>>> ObtenerTurnosPorTipoServicio(int IdTipoServicio, DateOnly? Fecha = null)
        {
            var Turnos = await ReadTurnoRepository.ObtenerPorTipoServicioAsync(IdTipoServicio, Fecha ?? ObtenerDiaActual());
            // No haber turnos no es un error: se devuelve la lista vacía
            return Result<IEnumerable<TurnoDto>>.Success(Mapper.Map<IEnumerable<TurnoDto>>(Turnos));
        }

        /// <summary>Turnos con el estado indicado en la fecha indicada (hoy si es null).</summary>
        public async Task<Result<IEnumerable<TurnoDto>>> ObtenerTurnosPorEstado(TurnoStatus Estado, DateOnly? Fecha = null)
        {
            var Turnos = await ReadTurnoRepository.ObtenerPorEstadoAsync(Estado, Fecha ?? ObtenerDiaActual());
            return Result<IEnumerable<TurnoDto>>.Success(Mapper.Map<IEnumerable<TurnoDto>>(Turnos));
        }
    }
}
