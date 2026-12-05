namespace Turnero.Enums
{
    /// <summary>
    /// Estados posibles de un turno. Cada valor corresponde a Estado.NumeroEstatus en la BD.
    /// Los números son explícitos para que no cambien si se reordena el enum, y empiezan en 1
    /// para que un valor sin asignar (0) sea rechazado por la llave foránea.
    /// </summary>
    public enum TurnoStatus
    {
        Esperando = 1,
        Llamando = 2,
        EnServicio = 3,
        Completado = 4,
        Cancelado = 5,
        NoShow = 6
    }
}
