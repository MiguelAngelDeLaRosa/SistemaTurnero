using Turnero.Utils;

namespace Turnero.Servicios.Interfaces
{
    /// <summary>
    /// Operaciones de escritura (reglas de negocio) sobre los turnos.
    /// Las operaciones que hace una estación sobre un turno están en IWriteEstacionService.
    /// </summary>
    /// <typeparam name="T">DTO que se devuelve (ej. TurnoDto).</typeparam>
    /// <typeparam name="TI">DTO para insertar (ej. TurnoInsertDto).</typeparam>
    public interface IWriteTurnoService<T, TI>
    {
        Task<Result<T>> TomarTurno(TI TurnoInsertDto);
    }
}
