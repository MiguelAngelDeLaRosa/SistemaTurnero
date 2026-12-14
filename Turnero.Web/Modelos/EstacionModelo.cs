namespace Turnero.Web.Modelos
{
    /// <summary>Estación con el turno que tiene asignado (null = libre).</summary>
    public class EstacionModelo
    {
        public int IdEstacion { get; set; }
        public string NombreEstacion { get; set; } = string.Empty;
        public TurnoModelo? TurnoActual { get; set; }
    }
}
