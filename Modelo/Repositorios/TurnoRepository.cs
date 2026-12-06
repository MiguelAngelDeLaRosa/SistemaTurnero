using Microsoft.EntityFrameworkCore;
using Turnero.Entidades;
using Turnero.Enums;
using Turnero.Modelo.Interfaces;

namespace Turnero.Modelo.Repositorios
{
    public class TurnoRepository : Repository<Turno>, ITurnoReadRepository, ITurnoWriteRepository
    {
        public TurnoRepository(TurneroContext Context) : base(Context)
        {
        }

        protected override IQueryable<Turno> Query()
            => base.Query().Include(t => t.TipoServicio).Include(t => t.Estado);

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

        // Se ordena por FechaEmision y no por Consecutivo porque el consecutivo se reinicia
        // por tipo de servicio; la hora de emisión refleja el orden real de llegada.
        public async Task<IEnumerable<Turno>> ObtenerPorTipoServicioAsync(int IdTipoServicio, DateOnly Dia)
            => await Query()
                .Where(t => t.IdTipoServicio == IdTipoServicio && t.FechaTurno == Dia)
                .OrderBy(t => t.FechaEmision)
                .ToListAsync();

        public async Task<IEnumerable<Turno>> ObtenerPorEstadoAsync(TurnoStatus Estado, DateOnly Dia)
            => await Query()
                .Where(t => t.NumeroEstatus == Estado && t.FechaTurno == Dia)
                .OrderBy(t => t.FechaEmision)
                .ToListAsync();

        // El número se repite cada día, por eso siempre se filtra también por FechaTurno
        public async Task<Turno?> ObtenerPorNumeroTurnoAsync(string NumeroTurno, DateOnly Dia)
            => await Query()
                .FirstOrDefaultAsync(t => t.NumeroTurno == NumeroTurno && t.FechaTurno == Dia);
    }
}
