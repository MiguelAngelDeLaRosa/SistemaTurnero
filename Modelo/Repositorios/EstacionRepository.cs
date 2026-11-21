using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class EstacionRepository : Repository<Estacion>, IEstacionReadRepository, IEstacionWriteRepository
    {
        public EstacionRepository(TurneroContext context) : base(context)
        {
        }

        protected override IQueryable<Estacion> Query()
            => base.Query()
                   .Include(e => e.turnoActual)
                       .ThenInclude(t => t!.TipoServicio);
    }
}
