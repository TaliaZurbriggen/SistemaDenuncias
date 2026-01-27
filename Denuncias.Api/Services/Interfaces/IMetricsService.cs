using Denuncias.Api.DTOs;
using Denuncias.Api.DTOs.Metrics;

namespace Denuncias.Api.Services.Interfaces
{
    public interface IMetricsService
    {
        Task<DashboardMetricsDto> GetDashboardAsync();
    }
}
