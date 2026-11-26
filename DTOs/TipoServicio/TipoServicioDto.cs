namespace Turnero.DTOs
{
    /// <summary>
    /// Datos de un tipo de servicio que se intercambian fuera de los repositorios.
    /// </summary>
    public class TipoServicioDto
    {
        public int IdTipoServicio { get; set; }
        public string NombreServicio { get; set; } = string.Empty;
        public string Siglas { get; set; } = string.Empty;
    }
}
