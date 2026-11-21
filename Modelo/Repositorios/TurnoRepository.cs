using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class TurnoRepository : Repository<Turno>, ITurnoReadRepository, ITurnoWriteRepository
    {
        public TurnoRepository(TurneroContext context) : base(context)
        {
        }

        protected override IQueryable<Turno> Query()
            => base.Query().Include(t => t.TipoServicio);
    }
}
