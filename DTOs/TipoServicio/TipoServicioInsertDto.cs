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
    }
}
