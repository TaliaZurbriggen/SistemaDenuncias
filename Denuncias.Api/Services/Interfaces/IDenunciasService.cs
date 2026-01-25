using Microsoft.EntityFrameworkCore;
using Denuncias.Api.Entities;
using Denuncias.Api.DTOs;

namespace Denuncias.Api.Services.Interfaces
{
    public interface IDenunciasService
    {
        Task<Denuncia> CrearDenunciaAsync(CrearDenunciaDto dto);
        Task CambiarEstadoDenunciaAsync(CambiarEstadoDenunciaDto dto);
        Task<List<HistorialDenunciaDto>> ObtenerHistorialDenunciaAsync(int denunciaId);
    }
}
