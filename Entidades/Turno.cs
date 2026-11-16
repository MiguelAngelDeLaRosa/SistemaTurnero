using Turnero.Enums;

namespace Turnero.Entidades
{
    public class Turno
    {
        public int IdTurno { get; set; }
        public string numeroTurno { get; set; }
        public TurnoStatus estado { get; set; }
        public TipoServicio TipoServicio { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaLlamado { get; set; }
        public DateTime? FechaEnServicio { get; set; }
        public DateTime? FechaFinalizado { get; set; }
    }
}
