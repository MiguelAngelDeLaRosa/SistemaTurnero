using System.ComponentModel.DataAnnotations;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos para actualizar un tipo de servicio existente (identificado por IdTipoServicio).
    /// </summary>
    public class TipoServicioUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int IdTipoServicio { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreServicio { get; set; } = string.Empty;

        // Siglas del servicio, máximo 3 caracteres (ej. "CAJ")
        [Required]
        [MaxLength(3)]
        public string Siglas { get; set; } = string.Empty;
    }
}
