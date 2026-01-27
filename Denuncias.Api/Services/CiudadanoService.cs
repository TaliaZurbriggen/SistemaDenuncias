using Denuncias.Api.Data;
using Denuncias.Api.DTOs;
using Denuncias.Api.Entities;
using Denuncias.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Denuncias.Api.Services
{
    public class CiudadanoService : ICiudadanoService
    {
        private readonly AppDbContext _context;

        public CiudadanoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Ciudadano> GetByDniAsync(int dni)
        {
            return await _context.Ciudadanos
                .FirstOrDefaultAsync(c => c.Dni == dni);
        }

        public async Task<Ciudadano> CreateAsync (CrearCiudadanoDto dto)
        {
            var existe = await _context.Ciudadanos
                .AnyAsync(c => c.Dni == dto.Dni);

            if (existe)
                throw new Exception("Ya existe un ciudadano con ese DNI");

            var ciudadano = new Ciudadano
            {
                Dni = dto.Dni,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Direccion = dto.Direccion,
                Localidad = dto.Localidad,
                Provincia = dto.Provincia,
                Telefono = dto.Telefono,
                Email = dto.Email,
            };
            
            _context.Ciudadanos.Add(ciudadano);
            await _context.SaveChangesAsync();
            return ciudadano;
        }
    }
}
