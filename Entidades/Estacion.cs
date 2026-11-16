namespace Turnero.Entidades
{
    public class Estacion
    {
        public int IdEstacion { get; set; }
        public string NombreEstacion { get; set; }
        public Turno? turnoActual { get; set; }
    }
}
