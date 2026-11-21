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

        protected override IQueryable<Estacion> Query()
            => base.Query()
                   .Include(e => e.TurnoActual)
                       .ThenInclude(t => t!.TipoServicio);
    }
}
