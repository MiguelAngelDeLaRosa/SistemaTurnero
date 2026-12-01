using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Operaciones de escritura (reglas de negocio) sobre los turnos.
    /// Todas devuelven un Result: Result&lt;T&gt; cuando regresan un dato y Result cuando no.
    /// </summary>
    /// <typeparam name="T">DTO que se devuelve (ej. TurnoDto).</typeparam>
    /// <typeparam name="TI">DTO para insertar (ej. TurnoInsertDto).</typeparam>
    /// <typeparam name="TU">DTO para actualizar (ej. TurnoUpdateDto).</typeparam>
    public interface IWriteTurnoService<T, TI, TU>
    {
        Task<Result<T>> TomarTurno(TI TurnoInsertDto);
        Task<Result> LlamarTurno(int IdTurno);
        Task<Result> AtenderTurno(int IdTurno, int IdEstacion);
        Task<Result> CompletarTurno(int IdTurno);
        Task<Result> CancelarTurno(int IdTurno);
    }
}
