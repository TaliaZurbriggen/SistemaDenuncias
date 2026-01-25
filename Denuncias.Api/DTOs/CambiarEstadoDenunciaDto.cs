namespace Denuncias.Api.DTOs
{
    public class CambiarEstadoDenunciaDto
    {
        public int DenunciaId { get; set; }
        public int NuevoEstadoId { get; set; }
        public int UsuarioInternoId { get; set; }
        public string? Observacion { get; set; }
    }
}
