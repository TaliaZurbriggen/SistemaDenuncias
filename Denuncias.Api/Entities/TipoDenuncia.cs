namespace Denuncias.Api.Entities
{
    public class TipoDenuncia
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public ICollection<Denuncia> Denuncias { get; set; } = new List<Denuncia>();
    }
}
