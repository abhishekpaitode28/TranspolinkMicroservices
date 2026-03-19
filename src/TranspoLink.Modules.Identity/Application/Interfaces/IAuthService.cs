using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Application.DTOs;

namespace TranspoLink.Modules.Identity.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto,string ipAddress);

        Task<AuthResponseDto> LoginAsync(LoginDto dto,string ipAddress);
         Task<AuthResponseDto> RefreshTokenAsync(string token,string ipAddress);

        Task RevokeTokenAsync(string refreshToken,string ipAddress);

        Task  LogoutAllAsync(Guid userId,string ipAddress);


    }
}
