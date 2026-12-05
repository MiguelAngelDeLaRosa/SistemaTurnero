using Turnero.Servicios.Interfaces;
using Turnero.Utils;

namespace Turnero.Servicios.Negocio
{
    /// <summary>
    /// Reglas de negocio de las estaciones al operar sobre los turnos.
    /// Aún sin dependencias: los repositorios se inyectarán cuando se implementen los métodos.
    /// </summary>
    public class EstacionService : IWriteEstacionService
    {
        public Task<Result> LlamarTurno(int IdTurno)
        {
            throw new NotImplementedException();
        }

        public Task<Result> AtenderTurno(int IdTurno, int IdEstacion)
        {
            throw new NotImplementedException();
        }

        public Task<Result> CompletarTurno(int IdTurno)
        {
            throw new NotImplementedException();
        }

        public Task<Result> CancelarTurno(int IdTurno)
        {
            throw new NotImplementedException();
        }
    }
}
