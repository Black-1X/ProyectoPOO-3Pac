using Donors777.API.Dtos.Donadores;
using Donors777.API.Entities;

namespace Donors777.API.Mappers
{
    public static class DonadorMapper
    {
        // en lo que el usuario envia a la entidad que se guarda en la base de datos
        public static DonadorEntity ToEntity(CreateDonadorDto dto)
        {
            return new DonadorEntity
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                DNI = dto.DNI,
                TipoSangre = dto.TipoSangre,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                FechaNacimiento = dto.FechaNacimiento,

                Disponible = true
            };
        }

        // aqui la entidad se convierte en el DTO que se devuelve al usuario
        public static ResponseDonadorDto ToDto(DonadorEntity entity)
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

        // Pasa los cambios del DTO a una entidad que ya existe
        public static void UpdateEntity(UpdateDonadorDto dto, DonadorEntity entity)
        {
            entity.Nombre = dto.Nombre;
            entity.Apellido = dto.Apellido;
            entity.DNI = dto.DNI;
            entity.TipoSangre = dto.TipoSangre;
            entity.Telefono = dto.Telefono;
            entity.Correo = dto.Correo;
            entity.FechaNacimiento = dto.FechaNacimiento;
            entity.FechaUltimaDonacion = dto.FechaUltimaDonacion;
            entity.Disponible = dto.Disponible;
            entity.FechaActualizacion = DateTime.UtcNow;
        }
    }
}