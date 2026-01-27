using Denuncias.Api.DTOs;
using Denuncias.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Denuncias.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CiudadanosController : ControllerBase
    {
        private readonly ICiudadanoService _service;

        public CiudadanosController(ICiudadanoService service)
        {
            _service = service;
        }

        [HttpGet("dni/{dni}")]
        public async Task<IActionResult> GetByDni(int dni)
        {
            var ciudadano = await _service.GetByDniAsync(dni);

            if (ciudadano == null) 
                return NotFound("Ciudadano no encontrado");

            return Ok(ciudadano);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CrearCiudadanoDto dto)
        {
            var ciudadano = await _service.CreateAsync(dto);
            return Ok(ciudadano);
        }
    }
}
