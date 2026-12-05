using Turnero.Enums;

namespace Turnero.Entidades
{
    /// <summary>
    /// Catálogo de estados de un turno. Sus filas se siembran por migración (TurneroContext).
    /// </summary>
    public class Estado
    {
        public int IdEstado { get; set; }

        // Clave alterna única: es la que referencian los turnos, así el código usa el enum
        // directamente sin tener que buscar el IdEstado
        public TurnoStatus NumeroEstatus { get; set; }

        // Nombre legible del estado para mostrar
        public string Estatus { get; set; } = string.Empty;
    }
}
