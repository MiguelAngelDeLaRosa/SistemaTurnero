namespace Turnero.DTOs
{
    /// <summary>
    /// Datos de una estación que se intercambian fuera de los repositorios.
    /// Al insertar o actualizar solo se usa IdTurnoActual; TurnoActual es informativo (solo lectura).
    /// </summary>
    public class EstacionDto
    {
        public int IdEstacion { get; set; }
        public string NombreEstacion { get; set; } = string.Empty;
        public int? IdTurnoActual { get; set; }
        public TurnoDto? TurnoActual { get; set; }
    }
}
