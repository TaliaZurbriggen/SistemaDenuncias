using Denuncias.Api.DTOs;
using Denuncias.Api.DTOs.Auth;
namespace Denuncias.Api.Services.Interfaces {

    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<UserMeDto> GetMeAsync(int userId);
    }
}