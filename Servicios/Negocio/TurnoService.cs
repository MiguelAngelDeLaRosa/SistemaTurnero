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
        private readonly ITipoServicioReadRepository _tipoServicioReadRepository;

        public TurnoService(ITurnoWriteRepository writeTurnoService, ITurnoReadRepository readTurnoService, ITipoServicioReadRepository tipoServicioReadRepository)
        {
            _writeTurnoRepository = writeTurnoService;
            _readTurnoRepository = readTurnoService;
            _tipoServicioReadRepository = tipoServicioReadRepository;
        }

        public async Task<TurnoDto> TomarTurno(TurnoInsertDto turnoInsertDto)
        {
            // TODO: Implementar la lógica para tomar un turno.
            // Se debe crear un numero de turno unico, debe empezar con la letra del tipo de servicio y un numero correlativo.
            // para ello se deben crear los tipos de servicio primero para obtener la letra del tipo de servicio y luego contar cuantos turnos
            // hay de ese tipo de servicio para generar el numero correlativo.
            throw new NotImplementedException();
        }

        private async Task<string> GenerarNumeroTurno(int idTipoServicio)
        {
            var tipoServicio = await _tipoServicioReadRepository.GetByIdAsync(idTipoServicio);
            var ultimoTurno = await _readTurnoRepository.ObtenerUltimoTurnoDelDiaAsync(idTipoServicio, DateOnly.FromDateTime(DateTime.Now));
            int consecutivo = ultimoTurno.Consecutivo++;
            string inicial = tipoServicio.Siglas;
            return $"{inicial}{consecutivo:000}";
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
