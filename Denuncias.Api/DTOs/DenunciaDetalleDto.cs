namespace Denuncias.Api.DTOs
{
    public class DenunciaDetalleDto
    {
        public int Id { get; set; }
        public string NroExpediente { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string TipoDenuncia { get; set; } = string.Empty;
        public string EstadoActual { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaUltimaActualizacion { get; set; }

        public string CiudadanoNombre { get; set; } = string.Empty;
        public string CiudadanoApellido { get; set; } = string.Empty;
        public int CiudadanoDNI { get; set; }
        public string CiudadanoEmail { get; set; } = string.Empty;

    }
}
