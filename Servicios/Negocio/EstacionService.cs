using Turnero.Entidades;
using Turnero.Enums;
using Turnero.Modelo.Interfaces;
using Turnero.Servicios.Interfaces;
using Turnero.Utils;

namespace Turnero.Servicios.Negocio
{
    /// <summary>
    /// Reglas de negocio de las estaciones al operar sobre los turnos.
    /// Flujo permitido: Esperando → Llamando → EnServicio → Completado;
    /// se puede cancelar mientras el turno está Esperando o Llamando.
    /// </summary>
    public class EstacionService : IWriteEstacionService
    {
        private readonly ITurnoWriteRepository WriteTurnoRepository;
        private readonly ITurnoReadRepository ReadTurnoRepository;
        private readonly IEstacionWriteRepository WriteEstacionRepository;
        private readonly IEstacionReadRepository ReadEstacionRepository;

        public EstacionService(ITurnoWriteRepository WriteTurnoRepository, ITurnoReadRepository ReadTurnoRepository,
                               IEstacionWriteRepository WriteEstacionRepository, IEstacionReadRepository ReadEstacionRepository)
        {
            this.WriteTurnoRepository = WriteTurnoRepository;
            this.ReadTurnoRepository = ReadTurnoRepository;
            this.WriteEstacionRepository = WriteEstacionRepository;
            this.ReadEstacionRepository = ReadEstacionRepository;
        }

        public async Task<Result> LlamarTurno(int IdTurno)
        {
            var Cambio = await CambiarEstadoAsync(IdTurno, "llamar", TurnoStatus.Llamando,
                                                  t => t.FechaLlamado = DateTime.UtcNow,
                                                  TurnoStatus.Esperando);
            if (!Cambio.IsSuccess)
                return Cambio;

            await WriteTurnoRepository.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> AtenderTurno(int IdTurno, int IdEstacion)
        {
            // La estación se valida antes que el turno para no dejar el turno marcado
            // en el contexto si la estación no puede atenderlo
            var Estacion = await ReadEstacionRepository.GetByIdAsync(IdEstacion);
            if (Estacion is null)
                return Result.Failure("La estación no existe", TipoError.NoEncontrado);
            if (Estacion.IdTurnoActual is not null)
                return Result.Failure("La estación ya está atendiendo otro turno", TipoError.Conflicto);

            var Cambio = await CambiarEstadoAsync(IdTurno, "atender", TurnoStatus.EnServicio,
                                                  t => t.FechaEnServicio = DateTime.UtcNow,
                                                  TurnoStatus.Llamando);
            if (!Cambio.IsSuccess)
                return Cambio;

            Estacion.IdTurnoActual = IdTurno;
            WriteEstacionRepository.Update(Estacion);

            // Los repositorios comparten el contexto: turno y estación se guardan en una sola transacción
            await WriteTurnoRepository.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> CompletarTurno(int IdTurno)
        {
            var Cambio = await CambiarEstadoAsync(IdTurno, "completar", TurnoStatus.Completado,
                                                  t => t.FechaFinalizado = DateTime.UtcNow,
                                                  TurnoStatus.EnServicio);
            if (!Cambio.IsSuccess)
                return Cambio;

            await LiberarEstacionAsync(IdTurno);
            await WriteTurnoRepository.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> CancelarTurno(int IdTurno)
        {
            var Cambio = await CambiarEstadoAsync(IdTurno, "cancelar", TurnoStatus.Cancelado,
                                                  t => t.FechaFinalizado = DateTime.UtcNow,
                                                  TurnoStatus.Esperando, TurnoStatus.Llamando);
            if (!Cambio.IsSuccess)
                return Cambio;

            // Con el flujo actual un turno cancelable aún no tiene estación, pero se libera por si
            // algún dato quedó inconsistente y la estación no se quede ocupada para siempre
            await LiberarEstacionAsync(IdTurno);
            await WriteTurnoRepository.SaveChangesAsync();
            return Result.Success();
        }

        /// <summary>
        /// Valida que el turno exista y esté en uno de los estados permitidos, y lo deja marcado
        /// para actualizarse con el nuevo estado. No guarda: el método público decide cuándo.
        /// </summary>
        private async Task<Result> CambiarEstadoAsync(int IdTurno, string Accion, TurnoStatus NuevoEstado,
                                                      Action<Turno> AsignarFecha, params TurnoStatus[] EstadosPermitidos)
        {
            var Turno = await ReadTurnoRepository.GetByIdAsync(IdTurno);
            if (Turno is null)
                return Result.Failure("El turno no existe", TipoError.NoEncontrado);

            if (!EstadosPermitidos.Contains(Turno.NumeroEstatus))
                return Result.Failure($"No se puede {Accion} un turno en estado {Turno.Estado.Estatus}", TipoError.Conflicto);

            Turno.NumeroEstatus = NuevoEstado;
            AsignarFecha(Turno);

            // GetByIdAsync no rastrea la entidad, por eso hay que marcarla explícitamente
            WriteTurnoRepository.Update(Turno);
            return Result.Success();
        }

        private async Task LiberarEstacionAsync(int IdTurno)
        {
            var Estacion = await ReadEstacionRepository.ObtenerPorTurnoActualAsync(IdTurno);
            if (Estacion is null)
                return;

            Estacion.IdTurnoActual = null;
            WriteEstacionRepository.Update(Estacion);
        }
    }
}
