namespace Denuncias.Api.Entities
{
    public class UsuarioInterno
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        //Rol
        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;

        //Historial de acciones
        public ICollection<HistorialEstado> HistorialEstados { get; set; } = new List<HistorialEstado>();
    }
}
