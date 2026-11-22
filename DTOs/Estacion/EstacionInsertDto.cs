using System.ComponentModel.DataAnnotations;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos necesarios para crear una estación. El Id lo genera la base de datos
    /// y la estación se crea libre (sin turno actual).
    /// </summary>
    public class EstacionInsertDto
    {
        [Required]
        [MaxLength(100)]
        public string NombreEstacion { get; set; } = string.Empty;
    }
}
