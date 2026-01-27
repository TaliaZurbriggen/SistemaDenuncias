namespace Denuncias.Api.Entities
{
    public class ObservacionDenuncia
    {
        public int Id { get; set; }

        public int DenunciaId { get; set; }
        public Denuncia Denuncia { get; set; }

        public int UsuarioInternoId { get; set; }
        public UsuarioInterno UsuarioInterno { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}
