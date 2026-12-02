using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
    // Campos base que heredan todas las tablas
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
<<<<<<< HEAD
        public DateTime FechaCreación { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualización { get; set; }
=======
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }
>>>>>>> 0d4d91e0783765d1277b531488f19e6021ff746b
    }
}