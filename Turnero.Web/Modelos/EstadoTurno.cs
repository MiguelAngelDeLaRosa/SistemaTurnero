namespace Turnero.Web.Modelos
{
    /// <summary>
    /// Mismos valores que TurnoStatus de la API, que los envía como número.
    /// </summary>
    public enum EstadoTurno
    {
        Esperando = 1,
        Llamando = 2,
        EnServicio = 3,
        Completado = 4,
        Cancelado = 5,
        NoShow = 6
    }
}
