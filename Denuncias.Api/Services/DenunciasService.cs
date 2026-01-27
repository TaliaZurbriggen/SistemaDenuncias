using Denuncias.Api.Data;
using Denuncias.Api.DTOs;
using Denuncias.Api.Entities;
using Denuncias.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Denuncias.Api.Middlewares;

namespace Denuncias.Api.Services
{
    public class DenunciasService : IDenunciasService
    {
        private readonly AppDbContext _context;

        public DenunciasService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Denuncia> CrearDenunciaAsync (CrearDenunciaDto dto)
        {
            var ciudadanoExiste = await _context.Ciudadanos
                .AnyAsync(c => c.Id == dto.CiudadanoId);

            if (!ciudadanoExiste)
                throw new KeyNotFoundException("El ciudadano no existe");
            

            var tipoDenunciaExiste = await _context.TiposDenuncia
                .AnyAsync(t => t.Id == dto.TipoDenunciaId);

            if (!tipoDenunciaExiste)    
                throw new KeyNotFoundException("El tipo de denuncia no existe");
 
            var estadoInicial = await _context.EstadosDenuncia
                .FirstAsync(e => e.Nombre == "Pendiente");

            var denuncia = new Denuncia
            {
                Descripcion = dto.Descripcion,
                CiudadanoId = dto.CiudadanoId,
                TipoDenunciaId = dto.TipoDenunciaId,
                EstadoActualId = estadoInicial.Id,
                FechaCreacion = DateTime.UtcNow,
                FechaUltimaActualizacion = DateTime.UtcNow,
                NroExpediente = Guid.NewGuid().ToString("N")[..8]
            };

            _context.Denuncias.Add(denuncia);
            await _context.SaveChangesAsync();

            var historial = new HistorialEstado
            {
                DenunciaId = denuncia.Id,
                EstadoAnteriorId = estadoInicial.Id,
                EstadoNuevoId = estadoInicial.Id,
                FechaCambio = DateTime.UtcNow,
                Observacion = "Creacion de la denuncia"
            };

            _context.HistorialesEstados.Add(historial);
            await _context.SaveChangesAsync();

            return denuncia;
        }

        public async Task CambiarEstadoDenunciaAsync (CambiarEstadoDenunciaDto dto)
        {
            var denuncia = await _context.Denuncias
                .FirstOrDefaultAsync(d => d.Id == dto.DenunciaId);

            if (denuncia == null)
                throw new KeyNotFoundException("La denuncia no existe");

            if (denuncia.EstadoActualId == dto.NuevoEstadoId)
                throw new Exception("La denuncia ya se encuentra en ese estado");
            
            var usuarioExiste = await _context.UsuariosInternos
                .AnyAsync(u => u.Id == dto.UsuarioInternoId);

            if (!usuarioExiste)
                throw new KeyNotFoundException("El usuario interno no existe.");


            var nuevoEstado = await _context.EstadosDenuncia
                .AnyAsync(e => e.Id == dto.NuevoEstadoId);

            if (!nuevoEstado)
                throw new KeyNotFoundException("El estado indicado no existe");

            var historial = new HistorialEstado
            {
                DenunciaId = denuncia.Id,
                EstadoAnteriorId = denuncia.EstadoActualId,
                EstadoNuevoId = dto.NuevoEstadoId,
                UsuarioInternoId = dto.UsuarioInternoId,
                FechaCambio = DateTime.UtcNow,
                Observacion = dto.Observacion
            };

            denuncia.EstadoActualId = dto.NuevoEstadoId;
            denuncia.FechaUltimaActualizacion = DateTime.UtcNow;

            _context.HistorialesEstados.Add(historial);
            await _context.SaveChangesAsync();

        }

        public async Task<List<HistorialDenunciaDto>> ObtenerHistorialDenunciaAsync (int denunciaId)
        {
            var existeDenuncia = await _context.Denuncias
                .AnyAsync(d => d.Id == denunciaId);

            if (!existeDenuncia)
                throw new KeyNotFoundException("Denuncia no existe");

            var historial = await _context.HistorialesEstados
                .Where(h => h.DenunciaId == denunciaId)
                .OrderBy(h => h.FechaCambio)
                .Select(h => new HistorialDenunciaDto
                {
                    Id = h.Id,
                    EstadoAnterior = h.EstadoAnterior.Nombre,
                    EstadoNuevo = h.EstadoNuevo.Nombre,
                    UsuarioInterno = h.UsuarioInterno.Nombre + " " + h.UsuarioInterno.Apellido,
                    FechaCambio = h.FechaCambio,
                    Observacion = h.Observacion
                })
                .ToListAsync();

            return historial;
        }

        public async Task<DenunciaDetalleDto> ObtenerDenunciaPorIdAsync (int id)
        { 
            var denuncia = await _context.Denuncias
                .Where (d => d.Id == id)
                .Select(d => new DenunciaDetalleDto
                {
                    Id = d.Id,
                    NroExpediente = d.NroExpediente,
                    Descripcion = d.Descripcion,
                    TipoDenuncia = d.TipoDenuncia.Nombre,
                    EstadoActual = d.EstadoActual.Nombre,
                    FechaCreacion = d.FechaCreacion,
                    FechaUltimaActualizacion = d.FechaUltimaActualizacion,
                    CiudadanoNombre = d.Ciudadano.Nombre,
                    CiudadanoApellido = d.Ciudadano.Apellido,
                    CiudadanoDNI = d.Ciudadano.Dni,
                    CiudadanoEmail = d.Ciudadano.Email
                })
                .FirstOrDefaultAsync();

            if (denuncia == null)
                throw new Exception("La denuncia no existe");
            
            return denuncia;
        }

        public async Task<List<DenunciaListadoDto>> ObtenerListadoAsync(
            int? estadoId,
            int? tipoDenunciaId,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            var query = _context.Denuncias.AsQueryable();

            if (estadoId.HasValue)
                query = query.Where(d => d.EstadoActualId == estadoId.Value);

            if (tipoDenunciaId.HasValue)
                query = query.Where(d => d.TipoDenunciaId == tipoDenunciaId.Value);

            if (fechaDesde.HasValue)
                query = query.Where(d => d.FechaCreacion >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(d => d.FechaCreacion <= fechaHasta.Value);

            var resultado = await query
                .OrderByDescending(d => d.FechaCreacion)
                .Select(d => new DenunciaListadoDto
                {
                    Id = d.Id,
                    NroExpediente = d.NroExpediente,
                    TipoDenuncia = d.TipoDenuncia.Nombre,
                    EstadoActual = d.EstadoActual.Nombre,
                    FechaCreacion = d.FechaCreacion
                })
                .ToListAsync();

            return resultado;
        }

        public async Task AgregarObservacionAsync (CrearObservacionDto dto, int usuarioInternoId)
        {
            var denuncia = await _context.Denuncias
                .FirstOrDefaultAsync(d => d.Id == dto.DenunciaId);

            if (denuncia == null)
                throw new KeyNotFoundException("La denuncia no existe");

            var observacion = new ObservacionDenuncia
            {
                DenunciaId = dto.DenunciaId,
                Texto = dto.Texto,
                UsuarioInternoId = usuarioInternoId,
                FechaCreacion = DateTime.UtcNow
            };

            _context.ObservacionesDenuncia.Add(observacion);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ObservacionDetalleDto>> ObtenerObservacionesAsync(int denunciaId)
        {
            return await _context.ObservacionesDenuncia
                .Where(o => o.DenunciaId == denunciaId)
                .Include(o => o.UsuarioInterno)
                .OrderBy(o => o.FechaCreacion)
                .Select(o => new ObservacionDetalleDto
                {
                    Fecha = o.FechaCreacion,
                    Texto = o.Texto,
                    UsuarioInterno = o.UsuarioInterno.Nombre + " " + o.UsuarioInterno.Apellido
                })
                .ToListAsync();
        }
    }
}
