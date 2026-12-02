using System.ComponentModel.DataAnnotations;

namespace Donors777.API.Entities
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }
    }
}