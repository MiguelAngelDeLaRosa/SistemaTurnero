using Turnero.Enums;

namespace Turnero.Servicios.Interfaces
{
    public interface IReadTurnoService<T>
    {
        Task<T> ObtenerTurnoPorId(int idTurno);
        Task<IEnumerable<T>> ObtenerTurnosPorTipoServicio(int idTipoServicio);
        Task<IEnumerable<T>> ObtenerTurnosPorEstado(TurnoStatus estado);
    }
}
