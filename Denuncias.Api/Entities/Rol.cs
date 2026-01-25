namespace Denuncias.Api.Entities
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<UsuarioInterno> UsuariosInternos { get; set; } = new List<UsuarioInterno>();
    }
}
