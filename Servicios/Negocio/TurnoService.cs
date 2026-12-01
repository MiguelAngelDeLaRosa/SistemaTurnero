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
    public class TurnoService : IWriteTurnoService<TurnoDto, TurnoInsertDto, TurnoUpdateDto>
    {
        // Número máximo de intentos para guardar un turno si otro tomó el mismo consecutivo al mismo tiempo
        private const int MaximoIntentos = 3;

        private readonly ITurnoWriteRepository WriteTurnoRepository;
        private readonly ITurnoReadRepository ReadTurnoRepository;
        private readonly ITipoServicioReadRepository TipoServicioReadRepository;

        public TurnoService(ITurnoWriteRepository WriteTurnoRepository, ITurnoReadRepository ReadTurnoRepository, ITipoServicioReadRepository TipoServicioReadRepository)
        {
            this.WriteTurnoRepository = WriteTurnoRepository;
            this.ReadTurnoRepository = ReadTurnoRepository;
            this.TipoServicioReadRepository = TipoServicioReadRepository;
        }

        /// <summary>
        /// Crea un turno nuevo para el tipo de servicio indicado, con número
        /// "SIGLAS-000" y consecutivo que se reinicia cada día por tipo de servicio.
        /// </summary>
        public async Task<Result<TurnoDto>> TomarTurno(TurnoInsertDto TurnoInsertDto)
        {
            // 1. El tipo de servicio debe existir: de él se toman las siglas del número de turno
            var TipoServicio = await TipoServicioReadRepository.GetByIdAsync(TurnoInsertDto.IdTipoServicio);
            if (TipoServicio is null)
                return Result<TurnoDto>.Failure("El tipo de servicio no existe");

            // 2. Datos iniciales del turno: empieza esperando, con la fecha/hora de emisión (UTC)
            //    y el día local al que pertenece (agrupa el consecutivo)
            var Turno = new Turno
            {
                IdTipoServicio = TipoServicio.IdTipoServicio,
                Estado = TurnoStatus.Esperando,
                FechaEmision = DateTime.UtcNow,
                FechaTurno = DateOnly.FromDateTime(DateTime.Now)
            };

            // 3. Registrar el turno en el contexto (todavía no se guarda en la BD)
            WriteTurnoRepository.Add(Turno);

            // 4. Calcular consecutivo y guardar. Si dos turnos del mismo servicio se crean al mismo
            //    tiempo, ambos pueden calcular el mismo consecutivo; el índice único de la BD rechaza
            //    el segundo y aquí se recalcula y se vuelve a intentar.
            for (int Intento = 1; Intento <= MaximoIntentos; Intento++)
            {
                await AsignarConsecutivoAsync(Turno, TipoServicio.Siglas);

                try
                {
                    await WriteTurnoRepository.SaveChangesAsync();
                    return Result<TurnoDto>.Success(ConvertirADto(Turno, TipoServicio));
                }
                catch (DbUpdateException Ex) when (EsConsecutivoDuplicado(Ex) && Intento < MaximoIntentos)
                {
                    // Otro turno ganó ese consecutivo: se repite el ciclo con el siguiente número
                }
                catch (DbUpdateException Ex) when (EsConsecutivoDuplicado(Ex))
                {
                    // Se agotaron los intentos
                    return Result<TurnoDto>.Failure("No se pudo generar el número de turno, intente de nuevo");
                }
            }

            // No se llega aquí: el ciclo siempre regresa (éxito o fallo) en el último intento
            return Result<TurnoDto>.Failure("No se pudo generar el número de turno, intente de nuevo");
        }

        /// <summary>
        /// Asigna al turno el siguiente consecutivo del día para su tipo de servicio
        /// y arma el número visible (ej. "CAJ-005").
        /// </summary>
        private async Task AsignarConsecutivoAsync(Turno Turno, string Siglas)
        {
            var UltimoTurno = await ReadTurnoRepository.ObtenerUltimoTurnoDelDiaAsync(Turno.IdTipoServicio, Turno.FechaTurno);

            // Si es el primer turno del día no hay "último" y se empieza en 1
            Turno.Consecutivo = (UltimoTurno?.Consecutivo ?? 0) + 1;
            Turno.NumeroTurno = $"{Siglas}-{Turno.Consecutivo:000}";
        }

        /// <summary>
        /// Indica si el error al guardar fue por violar el índice único
        /// (IdTipoServicio, FechaTurno, Consecutivo), es decir, un consecutivo repetido.
        /// </summary>
        private static bool EsConsecutivoDuplicado(DbUpdateException Ex)
            => Ex.InnerException is PostgresException PgEx
               && PgEx.SqlState == PostgresErrorCodes.UniqueViolation;

        /// <summary>
        /// Convierte la entidad Turno en TurnoDto para que la entidad no salga del servicio.
        /// </summary>
        private static TurnoDto ConvertirADto(Turno Turno, TipoServicio TipoServicio) => new TurnoDto
        {
            IdTurno = Turno.IdTurno,
            NumeroTurno = Turno.NumeroTurno,
            Estado = Turno.Estado,
            Consecutivo = Turno.Consecutivo,
            IdTipoServicio = Turno.IdTipoServicio,
            NombreServicio = TipoServicio.NombreServicio,
            FechaEmision = Turno.FechaEmision,
            FechaLlamado = Turno.FechaLlamado,
            FechaEnServicio = Turno.FechaEnServicio,
            FechaFinalizado = Turno.FechaFinalizado
        };

        public Task<Result> LlamarTurno(int IdTurno)
        {
            throw new NotImplementedException();
        }

        public Task<Result> AtenderTurno(int IdTurno, int IdEstacion)
        {
            throw new NotImplementedException();
        }

        public Task<Result> CompletarTurno(int IdTurno)
        {
            throw new NotImplementedException();
        }

        public Task<Result> CancelarTurno(int IdTurno)
        {
            throw new NotImplementedException();
        }
    }
}
