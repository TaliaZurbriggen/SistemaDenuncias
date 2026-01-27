using System;

namespace Denuncias.Api.DTOs
{
    public class CrearDenunciaDto
    {
        public int CiudadanoId { get; set; }
        public string Descripcion { get; set; }
        public int TipoDenunciaId { get; set; }
    }
}


