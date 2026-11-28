using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class TurnoRepository : Repository<Turno>, ITurnoReadRepository, ITurnoWriteRepository
    {
        public TurnoRepository(TurneroContext Context) : base(Context)
        {
        }

        protected override IQueryable<Turno> Query()
            => base.Query().Include(t => t.TipoServicio);

        public async Task<Turno?> ObtenerUltimoTurnoDelDiaAsync(int IdTipoServicio, DateOnly Dia)
        {
            // Busca los turnos del tipo de servicio en ese día (FechaTurno ya es el día local)
            // y se queda con el de mayor consecutivo. Usa el índice único
            // (IdTipoServicio, FechaTurno, Consecutivo) y solo trae un registro (LIMIT 1).
            return await Query()
                .Where(t => t.IdTipoServicio == IdTipoServicio && t.FechaTurno == Dia)
                .OrderByDescending(t => t.Consecutivo)
                .FirstOrDefaultAsync();
        }
    }
}
