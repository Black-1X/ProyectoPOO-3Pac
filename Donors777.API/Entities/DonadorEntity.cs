using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
    // Tabla de donadores en la base de datos
    public class DonadorEntity : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Apellido { get; set; }

        [Required]
        [MaxLength(20)]
        public string? DNI { get; set; }

        [Required]
        [MaxLength(5)]
        public string? TipoSangre { get; set; }

        [Required]
        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        public string? Correo { get; set; }

        public DateTime FechaNacimiento { get; set; }
        public DateTime? FechaUltimaDonación { get; set; }

        // Por defecto entra disponible para donar
        public bool Disponible { get; set; } = true;
    }
}