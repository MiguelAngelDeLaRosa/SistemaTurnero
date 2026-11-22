using System.ComponentModel.DataAnnotations;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos necesarios para crear un turno.
    /// El Id lo genera la base de datos; el Estado inicial (Esperando) y la
    /// FechaEmision se asignan al momento de crear el turno, no los envía el cliente.
    /// </summary>
    public class TurnoInsertDto
    {
        [Required]
        [MaxLength(20)]
        public string NumeroTurno { get; set; } = string.Empty;

        // Tipo de servicio al que pertenece el turno
        [Range(1, int.MaxValue)]
        public int IdTipoServicio { get; set; }
    }
}
