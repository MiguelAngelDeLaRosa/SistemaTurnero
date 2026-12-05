using Turnero.Enums;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos de un turno que se intercambian fuera de los repositorios.
    /// Al insertar o actualizar solo se usa IdTipoServicio; NombreServicio es informativo (solo lectura).
    /// </summary>
    public class TurnoDto
    {
        public int IdTurno { get; set; }
        public string NumeroTurno { get; set; } = string.Empty;
        public TurnoStatus NumeroEstatus { get; set; }
        public string? Estatus { get; set; }

        // Consecutivo del turno en su día y tipo de servicio (solo lectura, lo asigna el servicio)
        public int Consecutivo { get; set; }
        public int IdTipoServicio { get; set; }
        public string? NombreServicio { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaLlamado { get; set; }
        public DateTime? FechaEnServicio { get; set; }
        public DateTime? FechaFinalizado { get; set; }
    }
}
