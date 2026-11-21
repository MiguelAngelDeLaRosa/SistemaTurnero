using System.Linq.Expressions;

namespace Turnero.Modelo.Interfaces
{
    /// <summary>
    /// Operaciones de lectura (consultas) comunes a todas las entidades.
    /// </summary>
    public interface IReadRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Consulta personalizada: devuelve las entidades que cumplen el filtro.
        /// Ej: FindAsync(t => t.estado == TurnoStatus.Esperando)
        /// </summary>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> filtro);
    }
}
