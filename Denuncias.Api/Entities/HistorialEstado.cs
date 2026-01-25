namespace Denuncias.Api.Entities
{
    public class HistorialEstado
    {
        public int Id { get; set; }
        public DateTime FechaCambio { get; set; }
        public string Observacion { get; set; } = string.Empty;
        
        // Foreign Keys
        public int DenunciaId { get; set; }
        public Denuncia Denuncia { get; set; } = null!;

        public int? EstadoAnteriorId { get; set; }
        public EstadoDenuncia? EstadoAnterior { get; set; }

        public int EstadoNuevoId { get; set; }
        public EstadoDenuncia EstadoNuevo { get; set; } = null!;

        public int? UsuarioInternoId { get; set; }
        public UsuarioInterno? UsuarioInterno { get; set; }
    }
}
