using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Consultas de estaciones de la capa de servicio. Todas devuelven un Result.
    /// </summary>
    /// <typeparam name="T">DTO que se devuelve (ej. EstacionDto).</typeparam>
    public interface IReadEstacionService<T>
    {
        Task<Result<IEnumerable<T>>> ObtenerEstaciones();
        Task<Result<T>> ObtenerEstacionPorId(int IdEstacion);
    }
}
