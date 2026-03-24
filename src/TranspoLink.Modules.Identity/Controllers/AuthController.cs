using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Application.Services;
using TranspoLink.Modules.Identity.Infrastructure.Services;
using TranspoLink.SharedKernel.Interfaces;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Identity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly ICurrentUserService currUser;

        public AuthController(IAuthService authService, ICurrentUserService currUser)
        {
            this.authService = authService;
            this.currUser = currUser;
        }


        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var data = await authService.RegisterAsync(dto, currUser.IpAddress);
            return Created(string.Empty, ApiResponse<AuthResponseDto>.Ok(data, "Registration successful."));
        }

        [HttpPost("Login")]
        [AllowAnonymous]

        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var data = await authService.LoginAsync(dto, currUser.IpAddress);
            return Ok(ApiResponse<AuthResponseDto>.Ok(data, "Login successful."));
        }

        [HttpPost("refresh")]
        [AllowAnonymous]

        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var data = await authService.RefreshTokenAsync(dto.RefreshToken, currUser.IpAddress);
            return Ok(ApiResponse<AuthResponseDto>.Ok(data, "Token refreshed successfully."));


        }

        [HttpPost("logout")]
        [Authorize]

        public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
        {
            await authService.RevokeTokenAsync(dto.RefreshToken, currUser.IpAddress);
            return Ok(ApiResponse<string>.Ok(null!, "Logout successful."));
        }

        [HttpPost("logout-from-all-devices")]
        [Authorize]
        public async Task<IActionResult> LogoutFromAllDevices()
        {
            await authService.LogoutAllAsync(currUser.UserId, currUser.IpAddress);
            return Ok(ApiResponse<string>.Ok(null!, "Logged out from all devices successfully."));
        }
    }
}
