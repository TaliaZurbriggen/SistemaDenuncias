namespace Denuncias.Api.DTOs
{
    public class CrearObservacionDto
    {
        public int DenunciaId { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
