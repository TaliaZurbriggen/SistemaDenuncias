namespace Denuncias.Api.DTOs
{
    public class HistorialDenunciaDto
    {
        public int Id { get; set; }
        public string EstadoAnterior { get; set; } = string.Empty;

        public string EstadoNuevo { get; set; } = string.Empty;
        public string UsuarioInterno { get; set; } = string.Empty;
        public DateTime FechaCambio { get; set; }
        public string? Observacion { get; set; }
    }
}
