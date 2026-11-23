namespace Turnero.Servicios.Interfaces
{
    public interface IWriteTurnoService<T, TI, TU>
    {
        Task<T> TomarTurno(TI turnoInsertDto);
        Task LlamarTurno(int idTurno);
        Task AtenderTurno(int idTurno, int idEstacion);
        Task CompletarTurno(int idTurno);
        Task CancelarTurno(int idTurno);
    }
}
