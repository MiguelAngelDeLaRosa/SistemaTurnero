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
            // FechaEmision se guarda en UTC, así que el día local se convierte a un rango UTC
            // [InicioUtc, FinUtc). Si se filtrara por el día UTC, los turnos emitidos en la
            // tarde/noche (hora local) quedarían contados en el día siguiente.
            var InicioLocal = Dia.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local);
            var InicioUtc = InicioLocal.ToUniversalTime();
            var FinUtc = InicioLocal.AddDays(1).ToUniversalTime();

            // Se filtra por rango (no por .Date) para que la BD use el índice
            // (IdTipoServicio, FechaEmision), y se ordena por IdTurno porque es
            // autoincremental y nunca se repite. Solo se trae un registro (LIMIT 1).
            return await Query()
                .Where(t => t.IdTipoServicio == IdTipoServicio
                         && t.FechaEmision >= InicioUtc
                         && t.FechaEmision < FinUtc)
                .OrderByDescending(t => t.IdTurno)
                .FirstOrDefaultAsync();
        }
    }
}
