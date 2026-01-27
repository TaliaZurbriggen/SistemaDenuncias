using Denuncias.Api.Data;
using Denuncias.Api.Services.Interfaces;
using Denuncias.Api.DTOs.Auth;
using Denuncias.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Denuncias.Api.Helpers;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace Denuncias.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _context.UsuariosInternos
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("Usuario no encontrado");

            if(!PasswordHasher.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Contraseña incorrecta");

            var token = GenerarToken(user);

            return new LoginResponseDto
            {
                Token = token,
                Nombre = user.Nombre,
                Rol = user.Rol.Nombre
            };
        }

        public async Task<UserMeDto> GetMeAsync(int userId)
        {
            var user = await _context.UsuariosInternos
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new Exception("Usuario no encontrado");

            return new UserMeDto
            {
                Id = user.Id,
                Nombre = user.Nombre,
                Email = user.Email,
                Rol = user.Rol.Nombre
            };
        }

        private string GenerarToken(UsuarioInterno user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Nombre),
                new Claim(ClaimTypes.Role, user.Rol.Nombre),
                new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

       
    }
}
