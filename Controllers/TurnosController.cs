using System.Net;
using Microsoft.AspNetCore.Mvc;
using Turnero.DTOs;
using Turnero.Enums;
using Turnero.Servicios.Interfaces;

namespace Turnero.Controllers
{
    /// <summary>
    /// Endpoints de turnos: consultas, toma de turno y las operaciones que una estación
    /// realiza sobre un turno (llamar, atender, completar, cancelar).
    /// En las consultas con Fecha (yyyy-MM-dd), si no se envía se usa el día actual.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TurnosController : ControladorBase
    {
        private readonly IReadTurnoService<TurnoDto> ReadTurnoService;
        private readonly IWriteTurnoService<TurnoDto, TurnoInsertDto> WriteTurnoService;
        private readonly IWriteEstacionService WriteEstacionService;

        public TurnosController(IReadTurnoService<TurnoDto> ReadTurnoService,
                                IWriteTurnoService<TurnoDto, TurnoInsertDto> WriteTurnoService,
                                IWriteEstacionService WriteEstacionService)
        {
            this.ReadTurnoService = ReadTurnoService;
            this.WriteTurnoService = WriteTurnoService;
            this.WriteEstacionService = WriteEstacionService;
        }

        // ---------- Consultas ----------

        [HttpGet("{IdTurno:int}")]
        public async Task<IActionResult> ObtenerPorId(int IdTurno)
            => Responder(await ReadTurnoService.ObtenerTurnoPorId(IdTurno));

        [HttpGet("numero/{NumeroTurno}")]
        public async Task<IActionResult> ObtenerPorNumero(string NumeroTurno, [FromQuery] DateOnly? Fecha)
            => Responder(await ReadTurnoService.ObtenerTurnoPorNumero(NumeroTurno, Fecha));

        [HttpGet("tipo-servicio/{IdTipoServicio:int}")]
        public async Task<IActionResult> ObtenerPorTipoServicio(int IdTipoServicio, [FromQuery] DateOnly? Fecha)
            => Responder(await ReadTurnoService.ObtenerTurnosPorTipoServicio(IdTipoServicio, Fecha));

        // Estado acepta el nombre (Esperando) o el número (1) del enum
        [HttpGet("estado/{Estado}")]
        public async Task<IActionResult> ObtenerPorEstado(TurnoStatus Estado, [FromQuery] DateOnly? Fecha)
            => Responder(await ReadTurnoService.ObtenerTurnosPorEstado(Estado, Fecha));

        // ---------- Toma de turno ----------

        [HttpPost]
        public async Task<IActionResult> TomarTurno(TurnoInsertDto TurnoInsertDto)
        {
            var Resultado = await WriteTurnoService.TomarTurno(TurnoInsertDto);
            if (!Resultado.IsSuccess)
                return Responder(Resultado);

            // 201 con la cabecera Location apuntando a la consulta del turno creado
            return CreatedAtAction(nameof(ObtenerPorId), new { IdTurno = Resultado.Value!.IdTurno },
                                   ConstruirRespuesta(Resultado, HttpStatusCode.Created));
        }

        // ---------- Operaciones de la estación sobre el turno ----------

        [HttpPost("{IdTurno:int}/llamar")]
        public async Task<IActionResult> Llamar(int IdTurno)
            => Responder(await WriteEstacionService.LlamarTurno(IdTurno));

        [HttpPost("{IdTurno:int}/atender/{IdEstacion:int}")]
        public async Task<IActionResult> Atender(int IdTurno, int IdEstacion)
            => Responder(await WriteEstacionService.AtenderTurno(IdTurno, IdEstacion));

        [HttpPost("{IdTurno:int}/completar")]
        public async Task<IActionResult> Completar(int IdTurno)
            => Responder(await WriteEstacionService.CompletarTurno(IdTurno));

        [HttpPost("{IdTurno:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int IdTurno)
            => Responder(await WriteEstacionService.CancelarTurno(IdTurno));
    }
}
