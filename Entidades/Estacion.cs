namespace Turnero.Entidades
{
    /// <summary>
    /// Estación (ventanilla/módulo) que atiende turnos.
    /// </summary>
    public class Estacion
    {
        public int IdEstacion { get; set; }
        public string NombreEstacion { get; set; } = string.Empty;

        // Llave foránea y navegación hacia el turno que se atiende actualmente (null = libre)
        public int? IdTurnoActual { get; set; }
        public Turno? TurnoActual { get; set; }
    }
}
