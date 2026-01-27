using Denuncias.Api.DTOs;
using Denuncias.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Denuncias.Api.Services.Interfaces
{
    public interface IDenunciasService
    {
        Task<Denuncia> CrearDenunciaAsync(CrearDenunciaDto dto);
        Task CambiarEstadoDenunciaAsync(CambiarEstadoDenunciaDto dto);
        Task<List<HistorialDenunciaDto>> ObtenerHistorialDenunciaAsync(int denunciaId);
        Task<DenunciaDetalleDto> ObtenerDenunciaPorIdAsync(int id);
        Task<List<DenunciaListadoDto>> ObtenerListadoAsync(
            int? estadoId,
            int? tipoDenunciaId,
            DateTime? fechaDesde,
            DateTime? fechaHasta);

        Task AgregarObservacionAsync (CrearObservacionDto dto, int usuarioInternoId);
        Task<List<ObservacionDetalleDto>> ObtenerObservacionesAsync(int denunciaId);
    }
}
