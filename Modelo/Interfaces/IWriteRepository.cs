namespace Turnero.Modelo.Interfaces
{
    /// <summary>
    /// Operaciones de escritura (insert, update, delete) comunes a todas las entidades.
    /// </summary>
    public interface IWriteRepository<T> where T : class
    {
        /// <summary>Inserta la entidad y la devuelve con su Id generado.</summary>
        Task<T> AddAsync(T entidad);

        Task UpdateAsync(T entidad);

        /// <summary>Elimina la entidad. Devuelve false si no existe.</summary>
        Task<bool> DeleteAsync(int id);
    }
}
