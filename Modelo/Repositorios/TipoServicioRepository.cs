using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class TipoServicioRepository : Repository<TipoServicio>, ITipoServicioReadRepository, ITipoServicioWriteRepository
    {
        public TipoServicioRepository(TurneroContext Context) : base(Context)
        {
        }

        // Ordenados por nombre porque la lista se muestra al cliente para elegir servicio
        public override async Task<IEnumerable<TipoServicio>> GetAllAsync()
            => await Query().OrderBy(ts => ts.NombreServicio).ToListAsync();
    }
}
