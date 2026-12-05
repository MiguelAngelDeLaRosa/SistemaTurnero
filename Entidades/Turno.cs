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

        // Llave foránea hacia Estado.NumeroEstatus (no a IdEstado) y su navegación
        public TurnoStatus NumeroEstatus { get; set; }
        public Estado Estado { get; set; } = null!; // EF la asigna al cargar

        // Número correlativo del turno dentro del día y tipo de servicio (1, 2, 3...)
        public int Consecutivo { get; set; } = 0;

        // Día (hora local) al que pertenece el turno; el consecutivo se reinicia cada día
        public DateOnly FechaTurno { get; set; }

        // Llave foránea y navegación hacia el tipo de servicio del turno
        public int IdTipoServicio { get; set; }
        public TipoServicio TipoServicio { get; set; } = null!; // EF la asigna al cargar

        public DateTime FechaEmision { get; set; }
        public DateTime? FechaLlamado { get; set; }
        public DateTime? FechaEnServicio { get; set; }
        public DateTime? FechaFinalizado { get; set; }
    }
}
