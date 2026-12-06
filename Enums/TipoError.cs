namespace Turnero.Enums
{
    /// <summary>
    /// Motivo de fallo de una operación de servicio. La capa web lo traduce a código HTTP.
    /// </summary>
    public enum TipoError
    {
        // El recurso solicitado no existe
        NoEncontrado,

        // Los datos recibidos no son válidos
        Validacion,

        // La operación choca con el estado actual (ej. transición de estado no permitida)
        Conflicto
    }
}
