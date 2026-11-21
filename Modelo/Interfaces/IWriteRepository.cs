namespace Turnero.Modelo.Interfaces
{
    /// <summary>
    /// Operaciones de escritura (insert, update, delete) comunes a todas las entidades.
    /// </summary>
    public interface IWriteRepository<T> where T : class
    {
        /// <summary>Inserta la Entidad y la devuelve con su Id generado.</summary>
        Task<T> AddAsync(T Entidad);

        Task UpdateAsync(T Entidad);

        /// <summary>Elimina la Entidad. Devuelve false si no existe.</summary>
        Task<bool> DeleteAsync(int Id);
    }
}
