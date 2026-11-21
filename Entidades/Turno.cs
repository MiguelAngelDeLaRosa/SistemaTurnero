using Turnero.Enums;

namespace Turnero.Entidades
{
    /// <summary>
    /// Turno emitido para un cliente dentro de un tipo de servicio.
    /// </summary>
    public class Turno
    {
        public int IdTurno { get; set; }
        public string NumeroTurno { get; set; } = string.Empty;
        public TurnoStatus Estado { get; set; }

        // Llave foránea y navegación hacia el tipo de servicio del turno
        public int IdTipoServicio { get; set; }
        public TipoServicio TipoServicio { get; set; } = null!; // EF la asigna al cargar

        public DateTime FechaEmision { get; set; }
        public DateTime? FechaLlamado { get; set; }
        public DateTime? FechaEnServicio { get; set; }
        public DateTime? FechaFinalizado { get; set; }
    }
}
