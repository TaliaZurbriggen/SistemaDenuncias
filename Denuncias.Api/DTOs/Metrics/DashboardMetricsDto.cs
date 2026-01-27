namespace Denuncias.Api.DTOs.Metrics
{
    public class DashboardMetricsDto
    {
        public int TotalDenuncias { get; set; }
        public List<EstadoCantidadDto> DenunciasPorEstado { get; set; }
        public List<TipoCantidadDto> DenunciasPorTipo { get; set; }
        public int DenunciasHoy {  get; set; }
        public int DenunciasUltimaSemana { get; set; }
        public int DenunciasUltimoMes {  get; set; }
    }
}
