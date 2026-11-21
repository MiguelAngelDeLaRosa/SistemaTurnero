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
        protected readonly TurneroContext Context;
        protected readonly DbSet<T> Set;
        private readonly string NombreClave;

        protected Repository(TurneroContext Context)
        {
            this.Context = Context;
            Set = Context.Set<T>();

            // Nombre de la clave primaria (IdTurno, IdEstacion, ...) tomado del modelo de EF
            NombreClave = Context.Model.FindEntityType(typeof(T))!
                                  .FindPrimaryKey()!
                                  .Properties[0].Name;
        }

        /// <summary>Consulta base de solo lectura. Sobrescribir para agregar Include.</summary>
        protected virtual IQueryable<T> Query() => Set.AsNoTracking();

        // ---------- Lectura ----------

        public virtual async Task<IEnumerable<T>> GetAllAsync()
            => await Query().ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int Id)
            => await Query().FirstOrDefaultAsync(e => EF.Property<int>(e, NombreClave) == Id);

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> Filtro)
            => await Query().Where(Filtro).ToListAsync();

        // ---------- Escritura ----------

        public virtual async Task<T> AddAsync(T Entidad)
        {
            // Attach (y no Add): la Entidad nueva (Id = 0) queda como Added, pero las
            // relacionadas que ya existen (Id != 0, ej. el TipoServicio de un Turno)
            // quedan Unchanged, así EF no intenta insertarlas de nuevo.
            Set.Attach(Entidad);
            await Context.SaveChangesAsync();
            return Entidad;
        }

        public virtual async Task UpdateAsync(T Entidad)
        {
            Set.Update(Entidad);
            await Context.SaveChangesAsync();
        }

        public virtual async Task<bool> DeleteAsync(int Id)
        {
            var Entidad = await Set.FindAsync(Id);
            if (Entidad is null)
                return false;

            Set.Remove(Entidad);
            await Context.SaveChangesAsync();
            return true;
        }
    }
}
