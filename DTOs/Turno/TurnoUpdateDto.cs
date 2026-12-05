using System.ComponentModel.DataAnnotations;
using Turnero.Enums;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos para actualizar un turno existente (identificado por IdTurno).
    /// FechaEmision no se incluye porque no cambia después de crear el turno.
    /// </summary>
    public class TurnoUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int IdTurno { get; set; }

        [Required]
        [MaxLength(20)]
        public string NumeroTurno { get; set; } = string.Empty;

        // Estado del turno (Esperando, Llamando, EnServicio, ...)
        [EnumDataType(typeof(TurnoStatus))]
        public TurnoStatus NumeroEstatus { get; set; }

        [Range(1, int.MaxValue)]
        public int IdTipoServicio { get; set; }

        // Fechas que se van llenando conforme avanza el turno
        public DateTime? FechaLlamado { get; set; }
        public DateTime? FechaEnServicio { get; set; }
        public DateTime? FechaFinalizado { get; set; }
    }
}
