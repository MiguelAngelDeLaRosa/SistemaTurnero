using Turnero.DTOs;
using Turnero.Entidades;
using Turnero.Modelo.Interfaces;
using Turnero.Servicios.Interfaces;

namespace Turnero.Servicios.Negocio
{
    public class TurnoService : IWriteTurnoService<TurnoDto, TurnoInsertDto, TurnoUpdateDto>
    {
        private readonly ITurnoWriteRepository _writeTurnoRepository;
        private readonly ITurnoReadRepository _readTurnoRepository;

        public TurnoService(ITurnoWriteRepository writeTurnoService, ITurnoReadRepository readTurnoService)
        {
            _writeTurnoRepository = writeTurnoService;
            _readTurnoRepository = readTurnoService;
        }

        public async Task<TurnoDto> TomarTurno(TurnoInsertDto turnoInsertDto)
        {
            // TODO: Implementar la lógica para tomar un turno.
            // Se debe crear un numero de turno unico, debe empezar con la letra del tipo de servicio y un numero correlativo.
            // para ello se deben crear los tipos de servicio primero para obtener la letra del tipo de servicio y luego contar cuantos turnos
            // hay de ese tipo de servicio para generar el numero correlativo.
            throw new NotImplementedException();
        }

        public Task LlamarTurno(int idTurno)
        {
            throw new NotImplementedException();
        }

        public Task AtenderTurno(int idTurno, int idEstacion)
        {
            throw new NotImplementedException();
        }

        public Task CompletarTurno(int idTurno)
        {
            throw new NotImplementedException();
        }

        public Task CancelarTurno(int idTurno)
        {
            throw new NotImplementedException();
        }
    }
}
