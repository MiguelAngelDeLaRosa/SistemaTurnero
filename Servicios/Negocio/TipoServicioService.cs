using MapsterMapper;
using Turnero.DTOs;
using Turnero.Enums;
using Turnero.Modelo.Interfaces;
using Turnero.Servicios.Interfaces;
using Turnero.Utils;

namespace Turnero.Servicios.Negocio
{
    /// <summary>
    /// Consultas de los tipos de servicio. Por ahora solo lectura.
    /// </summary>
    public class TipoServicioService : IReadTipoServicioService<TipoServicioDto>
    {
        private readonly ITipoServicioReadRepository ReadTipoServicioRepository;
        private readonly IMapper Mapper;

        public TipoServicioService(ITipoServicioReadRepository ReadTipoServicioRepository, IMapper Mapper)
        {
            this.ReadTipoServicioRepository = ReadTipoServicioRepository;
            this.Mapper = Mapper;
        }

        public async Task<Result<IEnumerable<TipoServicioDto>>> ObtenerTiposServicio()
        {
            var TiposServicio = await ReadTipoServicioRepository.GetAllAsync();
            // No haber tipos de servicio no es un error: se devuelve la lista vacía
            return Result<IEnumerable<TipoServicioDto>>.Success(Mapper.Map<IEnumerable<TipoServicioDto>>(TiposServicio));
        }

        public async Task<Result<TipoServicioDto>> ObtenerTipoServicioPorId(int IdTipoServicio)
        {
            var TipoServicio = await ReadTipoServicioRepository.GetByIdAsync(IdTipoServicio);
            return TipoServicio is null
                ? Result<TipoServicioDto>.Failure("El tipo de servicio no existe", TipoError.NoEncontrado)
                : Result<TipoServicioDto>.Success(Mapper.Map<TipoServicioDto>(TipoServicio));
        }
    }
}
