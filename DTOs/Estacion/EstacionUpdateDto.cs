using System.ComponentModel.DataAnnotations;

namespace Turnero.DTOs
{
    /// <summary>
    /// Datos para actualizar una estación existente (identificada por IdEstacion).
    /// </summary>
    public class EstacionUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int IdEstacion { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreEstacion { get; set; } = string.Empty;

        // Turno que atiende la estación; null = la estación queda libre
        public int? IdTurnoActual { get; set; }
    }
}
