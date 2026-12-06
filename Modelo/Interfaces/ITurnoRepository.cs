using Turnero.Entidades;
using Turnero.Enums;

namespace Turnero.Modelo.Interfaces
{
    public interface ITurnoReadRepository : IReadRepository<Turno>
    {
        /// <summary>
        /// Devuelve el turno con el mayor Consecutivo del día indicado (FechaTurno) para un
        /// tipo de servicio, o null si ese día aún no hay turnos. Se usa para generar
        /// el consecutivo del siguiente turno.
        /// </summary>
        Task<Turno?> ObtenerUltimoTurnoDelDiaAsync(int IdTipoServicio, DateOnly Dia);

        /// <summary>
        /// Turnos de un tipo de servicio en el día indicado, en orden de llegada.
        /// </summary>
        Task<IEnumerable<Turno>> ObtenerPorTipoServicioAsync(int IdTipoServicio, DateOnly Dia);

        /// <summary>
        /// Turnos con el estado indicado en el día indicado, en orden de llegada.
        /// </summary>
        Task<IEnumerable<Turno>> ObtenerPorEstadoAsync(TurnoStatus Estado, DateOnly Dia);

        /// <summary>
        /// Turno con el número indicado (ej. "CAJ-005") en el día indicado, o null si no existe.
        /// </summary>
        Task<Turno?> ObtenerPorNumeroTurnoAsync(string NumeroTurno, DateOnly Dia);
    }

    public interface ITurnoWriteRepository : IWriteRepository<Turno>
    {
    }
}
