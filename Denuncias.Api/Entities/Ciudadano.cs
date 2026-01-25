namespace Denuncias.Api.Entities
{
    public class Ciudadano
    {
        public int Id { get; set; }
        public int Dni { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Localidad { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        //Navegación
        public ICollection<Denuncia> Denuncias { get; set; } = new List<Denuncia>();

    }

}
