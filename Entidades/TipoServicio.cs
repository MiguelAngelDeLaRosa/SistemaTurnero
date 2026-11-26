namespace Turnero.Entidades
{
    public class TipoServicio
    {
        public int IdTipoServicio { get; set; }
        public string NombreServicio { get; set; } = string.Empty;

        // Siglas del servicio (máx. 3 caracteres), se usan como prefijo del número de turno. Ej: "CAJ"
        public string Siglas { get; set; } = string.Empty;
    }
}
