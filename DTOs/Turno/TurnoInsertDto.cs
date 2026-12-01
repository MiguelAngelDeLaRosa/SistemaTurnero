using System.ComponentModel.DataAnnotations;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos necesarios para tomar (crear) un turno.
    /// El Id lo genera la base de datos; el NumeroTurno, el Consecutivo, el Estado inicial
    /// (Esperando) y las fechas los asigna el servicio, no los envía el cliente.
    /// </summary>
    public class TurnoInsertDto
    {
        // Tipo de servicio al que pertenece el turno
        [Range(1, int.MaxValue)]
        public int IdTipoServicio { get; set; }
    }
}
