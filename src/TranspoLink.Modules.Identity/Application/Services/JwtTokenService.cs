using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Domain.Entities;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace TranspoLink.Modules.Identity.Application.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        private readonly UserManager<ApplicationUser> _userManager;
        public JwtTokenService(IConfiguration config,
            UserManager<ApplicationUser> userManager)
        {
            this._configuration = config;
            this._userManager = userManager;
        }


        public async Task<string> GenerateToken(ApplicationUser user)
        {
            var roles= await _userManager.GetRolesAsync(user);

            var claims= new List<Claim>
            {
                 new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                 new Claim(JwtRegisteredClaimNames.Email, user.Email),
            };

            foreach(var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key= new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));

            var creds= new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var token= new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(20),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }


        public RefreshToken GetRefreshToken()
        {
            return new RefreshToken()
            {
                Token = Guid.NewGuid().ToString(),
                Expires = DateTime.UtcNow.AddDays(7)
            };
        }
    }
}
