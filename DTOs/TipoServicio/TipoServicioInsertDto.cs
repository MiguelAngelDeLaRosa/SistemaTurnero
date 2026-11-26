using System.ComponentModel.DataAnnotations;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos necesarios para crear un tipo de servicio. El Id lo genera la base de datos.
    /// </summary>
    public class TipoServicioInsertDto
    {
        [Required]
        [MaxLength(100)]
        public string NombreServicio { get; set; } = string.Empty;

        // Siglas del servicio, máximo 3 caracteres (ej. "CAJ")
        [Required]
        [MaxLength(3)]
        public string Siglas { get; set; } = string.Empty;
    }
}
