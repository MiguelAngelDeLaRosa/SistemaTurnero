using Mapster;
using Turnero.DTOs;
using Turnero.Entidades;

namespace Turnero.Mapper
{
    /// <summary>
    /// Configuración central de los mapeos entre entidades y DTOs (Mapster).
    /// Mapster la encuentra al escanear el ensamblado en Program.cs porque implementa IRegister.
    /// Las propiedades con el mismo nombre se mapean solas; aquí solo se declaran las excepciones.
    /// </summary>
    public class MapConfig : IRegister
    {
        public void Register(TypeAdapterConfig Config)
        {
            RegistrarTurno(Config);
            RegistrarTipoServicio(Config);
            RegistrarEstacion(Config);
        }

        /// <summary>Mapeos de la entidad Estacion y sus DTOs.</summary>
        private static void RegistrarEstacion(TypeAdapterConfig Config)
        {
            // TurnoActual reutiliza el mapeo Turno -> TurnoDto (NombreServicio y Estatus incluidos)
            Config.NewConfig<Estacion, EstacionDto>();
        }

        /// <summary>Mapeos de la entidad TipoServicio y sus DTOs.</summary>
        private static void RegistrarTipoServicio(TypeAdapterConfig Config)
        {
            // Mismos nombres en ambos lados; se declara para que Compile() lo valide al iniciar
            Config.NewConfig<TipoServicio, TipoServicioDto>();
        }

        /// <summary>Mapeos de la entidad Turno y sus DTOs.</summary>
        private static void RegistrarTurno(TypeAdapterConfig Config)
        {
            // Entidad -> DTO de lectura.
            // NombreServicio no existe en Turno: se toma de su TipoServicio (si viene cargado).
            Config.NewConfig<Turno, TurnoDto>()
                  .Map(Dto => Dto.NombreServicio,
                       Entidad => Entidad.TipoServicio != null ? Entidad.TipoServicio.NombreServicio : null)
                  .Map(Dto => Dto.Estatus,
                       Entidad => Entidad.Estado != null ? Entidad.Estado.Estatus : null);

            // DTO de inserción -> Entidad.
            // Solo trae IdTipoServicio; el resto (número, consecutivo, estado, fechas) lo asigna el servicio.
            Config.NewConfig<TurnoInsertDto, Turno>();

            // DTO de actualización -> Entidad existente (Mapper.Map(Dto, Entidad)).
            // IdTurno se ignora para no cambiar la clave primaria de una entidad que EF ya está siguiendo.
            Config.NewConfig<TurnoUpdateDto, Turno>()
                  .Ignore(Entidad => Entidad.IdTurno);
        }
    }
}
