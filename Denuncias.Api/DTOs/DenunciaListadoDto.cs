namespace Denuncias.Api.DTOs
{
    public class DenunciaListadoDto
    {
        public int Id { get; set; }
        public string NroExpediente { get; set; } = string.Empty;
        public string TipoDenuncia { get; set; } = string.Empty;
        public string EstadoActual { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}
