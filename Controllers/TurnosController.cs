using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Turnero.DTOs;
using Turnero.Enums;
using Turnero.Hubs;
using Turnero.Servicios.Interfaces;
using Turnero.Utils;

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
        private readonly IHubContext<TurnosHub> TurnosHub;

        public TurnosController(IReadTurnoService<TurnoDto> ReadTurnoService,
                                IWriteTurnoService<TurnoDto, TurnoInsertDto> WriteTurnoService,
                                IWriteEstacionService WriteEstacionService,
                                IHubContext<TurnosHub> TurnosHub)
        {
            this.ReadTurnoService = ReadTurnoService;
            this.WriteTurnoService = WriteTurnoService;
            this.WriteEstacionService = WriteEstacionService;
            this.TurnosHub = TurnosHub;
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

            await NotificarCambioAsync();

            // 201 con la cabecera Location apuntando a la consulta del turno creado
            return CreatedAtAction(nameof(ObtenerPorId), new { IdTurno = Resultado.Value!.IdTurno },
                                   ConstruirRespuesta(Resultado, HttpStatusCode.Created));
        }

        // ---------- Operaciones de la estación sobre el turno ----------

        [HttpPost("{IdTurno:int}/llamar/{IdEstacion:int}")]
        public async Task<IActionResult> Llamar(int IdTurno, int IdEstacion)
            => await ResponderYNotificar(await WriteEstacionService.LlamarTurno(IdTurno, IdEstacion));

        [HttpPost("{IdTurno:int}/atender/{IdEstacion:int}")]
        public async Task<IActionResult> Atender(int IdTurno, int IdEstacion)
            => await ResponderYNotificar(await WriteEstacionService.AtenderTurno(IdTurno, IdEstacion));

        [HttpPost("{IdTurno:int}/completar")]
        public async Task<IActionResult> Completar(int IdTurno)
            => await ResponderYNotificar(await WriteEstacionService.CompletarTurno(IdTurno));

        [HttpPost("{IdTurno:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int IdTurno)
            => await ResponderYNotificar(await WriteEstacionService.CancelarTurno(IdTurno));

        // ---------- Tiempo real ----------

        private async Task<IActionResult> ResponderYNotificar(Result Resultado)
        {
            if (Resultado.IsSuccess)
                await NotificarCambioAsync();

            return Responder(Resultado);
        }

        // Se notifica aquí y no en los servicios para que la lógica de negocio no dependa de SignalR.
        // El evento no lleva datos: cada pantalla vuelve a consultar solo lo que muestra.
        private Task NotificarCambioAsync()
            => TurnosHub.Clients.All.SendAsync(Hubs.TurnosHub.EventoTurnosActualizados);
    }
}
