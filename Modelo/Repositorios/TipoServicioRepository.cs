using Turnero.Entidades;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class TipoServicioRepository : Repository<TipoServicio>, ITipoServicioReadRepository, ITipoServicioWriteRepository
    {
        public TipoServicioRepository(TurneroContext context) : base(context)
        {
        }
    }
}
