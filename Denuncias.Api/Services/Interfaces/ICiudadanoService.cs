using Denuncias.Api.Entities;
using Denuncias.Api.DTOs;
namespace Denuncias.Api.Services.Interfaces
{
    public interface ICiudadanoService
    {
        Task<Ciudadano> GetByDniAsync(int dni);
        Task<Ciudadano> CreateAsync(CrearCiudadanoDto dto);
    }
}
