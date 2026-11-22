namespace Turnero.Servicios.Interfaces
{
    public interface IWriteTurnoService<T, TI, TU>
    {
        Task<T> TomarTurno(TI turnoInsertDto);
        Task CancelarTurno(int idTurno);
    }
}
