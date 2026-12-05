namespace Turnero.Modelo.Interfaces
{
    /// <summary>
    /// Operaciones de lectura (consultas) comunes a todas las entidades.
    /// Las consultas con filtros se declaran como métodos dedicados en la interfaz de cada
    /// entidad, para que la lógica de consulta no salga del repositorio.
    /// </summary>
    public interface IReadRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int Id);
    }
}
