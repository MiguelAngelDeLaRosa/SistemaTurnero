using Turnero.Entidades;

namespace Turnero.Modelo.Interfaces
{
    public interface IEstacionReadRepository : IReadRepository<Estacion>
    {
        /// <summary>
        /// Estación que está atendiendo el turno indicado, o null si ninguna lo tiene.
        /// No carga TurnoActual, para poder actualizarla junto con ese turno.
        /// </summary>
        Task<Estacion?> ObtenerPorTurnoActualAsync(int IdTurno);
    }

    public interface IEstacionWriteRepository : IWriteRepository<Estacion>
    {
    }
}
