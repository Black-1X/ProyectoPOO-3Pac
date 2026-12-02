using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
    public class DonadorEntity : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string DNI { get; set; } = string.Empty;

        [Required]
        [MaxLength(5)]
        public string TipoSangre { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Correo { get; set; }

        public DateTime FechaNacimiento { get; set; }
        public DateTime? FechaUltimaDonacion { get; set; }
        public bool Disponible { get; set; } = true;
    }
}