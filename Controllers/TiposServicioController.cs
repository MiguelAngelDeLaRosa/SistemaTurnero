using Microsoft.AspNetCore.Mvc;
using Turnero.DTOs;
using Turnero.Servicios.Interfaces;

namespace Turnero.Controllers
{
    /// <summary>Consulta de los tipos de servicio (los que el kiosco ofrece para tomar turno).</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TiposServicioController : ControladorBase
    {
        private readonly IReadTipoServicioService<TipoServicioDto> ReadTipoServicioService;

        public TiposServicioController(IReadTipoServicioService<TipoServicioDto> ReadTipoServicioService)
        {
            this.ReadTipoServicioService = ReadTipoServicioService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
            => Responder(await ReadTipoServicioService.ObtenerTiposServicio());

        [HttpGet("{IdTipoServicio:int}")]
        public async Task<IActionResult> ObtenerPorId(int IdTipoServicio)
            => Responder(await ReadTipoServicioService.ObtenerTipoServicioPorId(IdTipoServicio));
    }
}
