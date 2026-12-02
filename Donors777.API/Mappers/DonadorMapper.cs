using Donors777.API.Dtos.Donadores;
using Donors777.API.Entities;

namespace Donors777.API.Mappers
{
    // Convierte entre DonadorEntity y los DTOs
    public static class DonadorMapper
    {
        // Pasa de CreateDonadorDto a entidad para guardarlo
        public static DonadorEntity ToEntity(CreateDonadorDto dto)
        {
            return new DonadorEntity
            {
                Nombre = dto.Nombre?.Trim(),
                Apellido = dto.Apellido?.Trim(),
                DNI = dto.DNI?.Trim(),
                TipoSangre = dto.TipoSangre?.Trim().ToUpper(),
                Telefono = dto.Telefono?.Trim(),
                Correo = dto.Correo?.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                Disponible = true,
                FechaCreacion = DateTime.UtcNow
            };
        }

        // Actualiza los datos de un donador que ya existe
        public static void UpdateEntity(DonadorEntity entity, UpdateDonadorDto dto)
        {
            entity.Nombre = dto.Nombre?.Trim();
            entity.Apellido = dto.Apellido?.Trim();
            entity.DNI = dto.DNI?.Trim();
            entity.TipoSangre = dto.TipoSangre?.Trim().ToUpper();
            entity.Telefono = dto.Telefono?.Trim();
            entity.Correo = dto.Correo?.Trim();
            entity.FechaNacimiento = dto.FechaNacimiento;
            entity.FechaUltimaDonacion = dto.FechaUltimaDonacion;
            entity.Disponible = dto.Disponible;
            entity.FechaActualizacion = DateTime.UtcNow;
        }

        // Pasa de entidad a ResponseDonadorDto para devolverlo en la API
        public static ResponseDonadorDto ToResponseDto(DonadorEntity entity)
        {
            return new ResponseDonadorDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Apellido = entity.Apellido,
                DNI = entity.DNI,
                TipoSangre = entity.TipoSangre,
                Telefono = entity.Telefono,
                Correo = entity.Correo,
                FechaNacimiento = entity.FechaNacimiento,
                FechaUltimaDonacion = entity.FechaUltimaDonacion,
                Disponible = entity.Disponible,
                FechaCreacion = entity.FechaCreacion
            };
        }

        // Convierte una lista de entidades a lista de DTOs
        public static List<ResponseDonadorDto> ToResponseDtoList(List<DonadorEntity> entities)
        {
            return entities.Select(ToResponseDto).ToList();
        }
    }
}