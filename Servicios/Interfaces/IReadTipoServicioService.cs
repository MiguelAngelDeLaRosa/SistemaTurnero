using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Consultas de tipos de servicio de la capa de servicio. Todas devuelven un Result.
    /// </summary>
    /// <typeparam name="T">DTO que se devuelve (ej. TipoServicioDto).</typeparam>
    public interface IReadTipoServicioService<T>
    {
        Task<Result<IEnumerable<T>>> ObtenerTiposServicio();
        Task<Result<T>> ObtenerTipoServicioPorId(int IdTipoServicio);
    }
}
