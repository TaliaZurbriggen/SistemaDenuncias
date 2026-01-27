using System.Globalization;

namespace Denuncias.Api.Entities
{
    public class Denuncia
    {
        public int Id { get; set; }
        public string NroExpediente { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaUltimaActualizacion { get; set; }

        // Foreign Keys
        public int CiudadanoId { get; set; }
        public Ciudadano Ciudadano { get; set; } = null!;
       
        public int TipoDenunciaId { get; set; }
        public TipoDenuncia TipoDenuncia { get; set; } = null!;
       
        public int EstadoActualId { get; set; }
        public EstadoDenuncia EstadoActual { get; set; } = null!;

        //Historial de estados
        public ICollection<HistorialEstado> HistorialEstados { get; set; } = new List<HistorialEstado>();
        public ICollection<ObservacionDenuncia> Observaciones { get; set; }
    }
}
