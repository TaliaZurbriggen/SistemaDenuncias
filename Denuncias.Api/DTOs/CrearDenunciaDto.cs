using System;

namespace Denuncias.Api.DTOs
{
    public class CrearDenunciaDto
    {
        public string Descripcion { get; set; } = null!;
        public int CiudadanoId { get; set; }
        public int TipoDenunciaId { get; set; }
    }
}


