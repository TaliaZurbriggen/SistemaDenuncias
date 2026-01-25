using System;
using Denuncias.Api.DTOs;
using Denuncias.Api.Entities;
using Denuncias.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Denuncias.Api.Services.Interfaces;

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

        [HttpPost]
        public async Task<IActionResult> CrearDenuncia(CrearDenunciaDto dto)
        { 
           var denuncia = await _service.CrearDenunciaAsync(dto);

            return CreatedAtAction(nameof(CrearDenuncia), new
            {
                id = denuncia.Id,
                nroExpediente = denuncia.NroExpediente
            });
        }

        [HttpPut("cambiar-estado")]
        public async Task<IActionResult> CambiarEstadoDenuncia([FromBody]CambiarEstadoDenunciaDto dto)
        {
            try
            {
                await _service.CambiarEstadoDenunciaAsync(dto);
                return Ok("Estado actualizado correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}/historial")]
        public async Task<IActionResult> ObtenerHistorial(int id)
        {
            try
            {
                var historial = await _service.ObtenerHistorialDenunciaAsync(id);
                return Ok(historial);

            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerDenunciaPorIdAsync (int id)
        {
            try
            {
                var denuncia = await _service.ObtenerDenunciaPorIdAsync(id);
                return Ok(denuncia);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerListadoAsync (
            [FromQuery] int? estadoId,
            [FromQuery] int? tipoDenunciaId,
            [FromQuery] DateTime? fechaDesde,
            [FromQuery] DateTime? fechaHasta)
        {
            var denuncias = await _service.ObtenerListadoAsync(
                estadoId,
                tipoDenunciaId,
                fechaDesde,
                fechaHasta
            );

            return Ok(denuncias);
        }
    }
}

