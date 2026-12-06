using Turnero.Enums;
using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Consultas de turnos de la capa de servicio. Todas devuelven un Result.
    /// En las consultas por fecha, si Fecha es null se usa el día local actual.
    /// </summary>
    /// <typeparam name="T">DTO que se devuelve (ej. TurnoDto).</typeparam>
    public interface IReadTurnoService<T>
    {
        Task<Result<T>> ObtenerTurnoPorId(int IdTurno);
        Task<Result<T>> ObtenerTurnoPorNumero(string NumeroTurno, DateOnly? Fecha = null);
        Task<Result<IEnumerable<T>>> ObtenerTurnosPorTipoServicio(int IdTipoServicio, DateOnly? Fecha = null);
        Task<Result<IEnumerable<T>>> ObtenerTurnosPorEstado(TurnoStatus Estado, DateOnly? Fecha = null);
    }
}
