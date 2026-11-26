namespace Turnero.Modelo.Interfaces
{
    /// <summary>
    /// Operaciones de escritura (insert, update, delete) comunes a todas las entidades.
    /// Estas operaciones solo registran los cambios en memoria; para guardarlos en la
    /// base de datos se debe llamar a SaveChangesAsync (responsabilidad de los servicios).
    /// </summary>
    public interface IWriteRepository<T> where T : class
    {
        /// <summary>
        /// Marca la Entidad para insertarse. El Id generado queda asignado en la
        /// Entidad después de llamar a SaveChangesAsync.
        /// </summary>
        void Add(T Entidad);

        /// <summary>Marca la Entidad para actualizarse.</summary>
        void Update(T Entidad);

        /// <summary>Marca la Entidad para eliminarse. Devuelve false si no existe.</summary>
        Task<bool> DeleteAsync(int Id);

        /// <summary>
        /// Guarda en la base de datos todos los cambios pendientes del contexto
        /// (incluidos los hechos con otros repositorios en la misma petición).
        /// Devuelve el número de registros afectados.
        /// </summary>
        Task<int> SaveChangesAsync();
    }
}
