using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Operaciones que una estación realiza sobre los turnos (llamar, atender, completar, cancelar).
    /// No es genérica porque ningún método recibe ni devuelve DTOs, solo identificadores.
    /// </summary>
    public interface IWriteEstacionService
    {
        Task<Result> LlamarTurno(int IdTurno);
        Task<Result> AtenderTurno(int IdTurno, int IdEstacion);
        Task<Result> CompletarTurno(int IdTurno);
        Task<Result> CancelarTurno(int IdTurno);
    }
}
