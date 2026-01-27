using Denuncias.Api.Services.Interfaces;
using Denuncias.Api.Data;
using Denuncias.Api.DTOs.Metrics;
using Microsoft.EntityFrameworkCore;

namespace Denuncias.Api.Services
{
    public class MetricsService : IMetricsService
    {
        private readonly AppDbContext _context;

        public MetricsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardMetricsDto> GetDashboardAsync()
        {
            var hoy = DateTime.Today;

            return new DashboardMetricsDto
            {
                TotalDenuncias = await _context.Denuncias.CountAsync(),

                DenunciasPorEstado = await _context.Denuncias
                    .Include(d => d.EstadoActual)
                    .GroupBy(d => d.EstadoActual.Nombre)
                    .Select(g => new EstadoCantidadDto
                    {
                        Estado = g.Key,
                        Cantidad = g.Count()
                    })
                    .ToListAsync(),

                DenunciasPorTipo = await _context.Denuncias
                    .Include (d => d.TipoDenuncia)
                    .GroupBy(d => d.TipoDenuncia.Nombre)
                    .Select(g => new TipoCantidadDto
                    {
                        Tipo = g.Key,
                        Cantidad = g.Count()
                    })
                    .ToListAsync(),

                DenunciasHoy = await _context.Denuncias
                    .CountAsync(d => d.FechaCreacion >= hoy),

                DenunciasUltimaSemana = await _context.Denuncias
                    .CountAsync(d => d.FechaCreacion >= hoy.AddDays(-7)),

                DenunciasUltimoMes = await _context.Denuncias
                    .CountAsync(d => d.FechaCreacion >= hoy.AddMonths(-1))
            };
        }
    }
}
