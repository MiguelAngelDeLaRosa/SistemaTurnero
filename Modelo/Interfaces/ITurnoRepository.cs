using Turnero.Entidades;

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
    }

    public interface ITurnoWriteRepository : IWriteRepository<Turno>
    {
    }
}
