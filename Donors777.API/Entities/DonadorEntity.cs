using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
<<<<<<< HEAD
=======
    // Tabla de donadores en la base de datos
>>>>>>> 0d4d91e0783765d1277b531488f19e6021ff746b
    public class DonadorEntity : BaseEntity
    {
        [Required]
        [MaxLength(50)]
<<<<<<< HEAD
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
        public string Teléfono { get; set; } = string.Empty;
=======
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
>>>>>>> 0d4d91e0783765d1277b531488f19e6021ff746b

        [MaxLength(100)]
        public string? Correo { get; set; }

        public DateTime FechaNacimiento { get; set; }
<<<<<<< HEAD
        public DateTime? FechaUltimaDonación { get; set; }
=======
        public DateTime? FechaUltimaDonacion { get; set; }

        // Por defecto entra disponible para donar
>>>>>>> 0d4d91e0783765d1277b531488f19e6021ff746b
        public bool Disponible { get; set; } = true;
    }
}