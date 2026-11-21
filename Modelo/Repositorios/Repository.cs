using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    /// <summary>
    /// Implementación base con la lógica común de lectura y escritura.
    /// Cada repositorio concreto hereda de aquí y sobrescribe Query() para incluir sus relaciones.
    /// </summary>
    public abstract class Repository<T> : IReadRepository<T>, IWriteRepository<T> where T : class
    {
        protected readonly TurneroContext _context;
        protected readonly DbSet<T> _set;
        private readonly string _nombreClave;

        protected Repository(TurneroContext context)
        {
            _context = context;
            _set = context.Set<T>();

            // Nombre de la clave primaria (IdTurno, IdEstacion, ...) tomado del modelo de EF
            _nombreClave = context.Model.FindEntityType(typeof(T))!
                                  .FindPrimaryKey()!
                                  .Properties[0].Name;
        }

        /// <summary>Consulta base de solo lectura. Sobrescribir para agregar Include.</summary>
        protected virtual IQueryable<T> Query() => _set.AsNoTracking();

        // ---------- Lectura ----------

        public virtual async Task<IEnumerable<T>> GetAllAsync()
            => await Query().ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int id)
            => await Query().FirstOrDefaultAsync(e => EF.Property<int>(e, _nombreClave) == id);

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> filtro)
            => await Query().Where(filtro).ToListAsync();

        // ---------- Escritura ----------

        public virtual async Task<T> AddAsync(T entidad)
        {
            // Attach (y no Add): la entidad nueva (Id = 0) queda como Added, pero las
            // relacionadas que ya existen (Id != 0, ej. el TipoServicio de un Turno)
            // quedan Unchanged, así EF no intenta insertarlas de nuevo.
            _set.Attach(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public virtual async Task UpdateAsync(T entidad)
        {
            _set.Update(entidad);
            await _context.SaveChangesAsync();
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var entidad = await _set.FindAsync(id);
            if (entidad is null)
                return false;

            _set.Remove(entidad);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
