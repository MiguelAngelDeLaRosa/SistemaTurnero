namespace Turnero.Web.Modelos
{
    /// <summary>Datos de un turno que muestran las pantallas.</summary>
    public class TurnoModelo
    {
        public int IdTurno { get; set; }
        public string NumeroTurno { get; set; } = string.Empty;
        public EstadoTurno NumeroEstatus { get; set; }
        public string? Estatus { get; set; }
        public string? NombreServicio { get; set; }
        public DateTime FechaEmision { get; set; }
    }
}
