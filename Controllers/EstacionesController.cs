using Microsoft.AspNetCore.Mvc;
using Turnero.DTOs;
using Turnero.Servicios.Interfaces;

namespace Turnero.Controllers
{
    /// <summary>
    /// Consulta de estaciones con el turno que tienen asignado. Las operaciones sobre los turnos
    /// están en TurnosController porque la ruta gira alrededor del turno.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EstacionesController : ControladorBase
    {
        private readonly IReadEstacionService<EstacionDto> ReadEstacionService;

        public EstacionesController(IReadEstacionService<EstacionDto> ReadEstacionService)
        {
            this.ReadEstacionService = ReadEstacionService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
            => Responder(await ReadEstacionService.ObtenerEstaciones());

        [HttpGet("{IdEstacion:int}")]
        public async Task<IActionResult> ObtenerPorId(int IdEstacion)
            => Responder(await ReadEstacionService.ObtenerEstacionPorId(IdEstacion));
    }
}
