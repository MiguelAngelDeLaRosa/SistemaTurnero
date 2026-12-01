using Turnero.Enums;
using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Consultas de turnos de la capa de servicio. Todas devuelven un Result.
    /// </summary>
    /// <typeparam name="T">DTO que se devuelve (ej. TurnoDto).</typeparam>
    public interface IReadTurnoService<T>
    {
        Task<Result<T>> ObtenerTurnoPorId(int IdTurno);
        Task<Result<IEnumerable<T>>> ObtenerTurnosPorTipoServicio(int IdTipoServicio);
        Task<Result<IEnumerable<T>>> ObtenerTurnosPorEstado(TurnoStatus Estado);
    }
}
