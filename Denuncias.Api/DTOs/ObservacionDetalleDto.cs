namespace Denuncias.Api.DTOs
{
    public class ObservacionDetalleDto
    {
        public string UsuarioInterno { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
