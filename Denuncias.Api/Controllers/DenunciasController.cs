using System;
using Denuncias.Api.DTOs;
using Denuncias.Api.Entities;
using Denuncias.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Denuncias.Api.Services.Interfaces;
using Denuncias.Api.Middlewares;
using Microsoft.AspNetCore.Authorization;

namespace Denuncias.Api.Controllers {

    [ApiController]
    [Route("api/[controller]")]
    public class DenunciasController: ControllerBase
    {
        private readonly IDenunciasService _service;

        public DenunciasController(IDenunciasService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Operador judicial")]
        [HttpPost]
        public async Task<IActionResult> CrearDenuncia(CrearDenunciaDto dto)
        { 
           await _service.CrearDenunciaAsync(dto);
           return Ok("Denuncia creada correctamente.");
        }

        [Authorize(Roles = "Operador judicial")]
        [HttpPut("cambiar-estado")]
        public async Task<IActionResult> CambiarEstadoDenuncia([FromBody]CambiarEstadoDenunciaDto dto)
        {
            await _service.CambiarEstadoDenunciaAsync(dto);
            return Ok("Estado de denuncia actualizado correctamente.");
        }

        [Authorize(Roles = "Operador judicial, Supervisor")]
        [HttpGet("{id}/historial")]
        public async Task<IActionResult> ObtenerHistorial(int id)
        {
                await _service.ObtenerHistorialDenunciaAsync(id);
                return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDenunciaPorIdAsync (int id)
        {
            await _service.ObtenerDenunciaPorIdAsync(id);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerListadoAsync (
            [FromQuery] int? estadoId,
            [FromQuery] int? tipoDenunciaId,
            [FromQuery] DateTime? fechaDesde,
            [FromQuery] DateTime? fechaHasta)
        {
            await _service.ObtenerListadoAsync(
                estadoId,
                tipoDenunciaId,
                fechaDesde,
                fechaHasta
            );

            return Ok();
        }

        [Authorize(Roles = "Operador judicial")]
        [HttpPost("Observaciones")]
        public async Task<IActionResult> AgregarObservacion(CrearObservacionDto dto)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            await _service.AgregarObservacionAsync(dto, userId);
            return Ok("Observación agregada correctamente.");
        }

        [Authorize]
        [HttpGet("{id}/observaciones")]
        public async Task<IActionResult> GetObservaciones(int id)
        {
            var obs = await _service.ObtenerObservacionesAsync(id);
            return Ok(obs);
        }
    }
}

