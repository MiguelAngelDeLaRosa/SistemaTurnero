using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class EstacionRepository : Repository<Estacion>, IEstacionReadRepository, IEstacionWriteRepository
    {
        public EstacionRepository(TurneroContext Context) : base(Context)
        {
        }

        // Estado se incluye para que las pantallas distingan si el turno actual se está llamando o atendiendo
        protected override IQueryable<Estacion> Query()
            => base.Query()
                   .Include(e => e.TurnoActual)
                       .ThenInclude(t => t!.TipoServicio)
                   .Include(e => e.TurnoActual)
                       .ThenInclude(t => t!.Estado);

        // Ordenadas por nombre porque así se muestran en la pantalla de llamado
        public override async Task<IEnumerable<Estacion>> GetAllAsync()
            => await Query().OrderBy(e => e.NombreEstacion).ToListAsync();

        // Sin Include: si trajera TurnoActual, EF tendría dos instancias del mismo turno
        // (esta y la que el servicio está actualizando) y fallaría al guardar
        public async Task<Estacion?> ObtenerPorTurnoActualAsync(int IdTurno)
            => await Set.AsNoTracking().FirstOrDefaultAsync(e => e.IdTurnoActual == IdTurno);
    }
}
