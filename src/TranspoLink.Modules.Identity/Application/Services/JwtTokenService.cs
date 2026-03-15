using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.SharedKernel.Constants;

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


        public async Task<string> GenerateAccessToken(ApplicationUser user)
        {
            var roles= await _userManager.GetRolesAsync(user);

            var claims= new List<Claim>
            {
                 new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                 new Claim(JwtRegisteredClaimNames.Email, user.Email),
                 new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                 new Claim(AppConstants.JwtClaimUserId,user.Id.ToString()),
                 new Claim(AppConstants.JwtClaimName,user.FullName),
                 new Claim(AppConstants.JwtClaimEmail,user.Email),
                 new Claim(AppConstants.JwtClaimRole,string.Join(",",roles))
            };

            foreach(var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key= new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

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


        public RefreshToken GenerateRefreshToken(string ipAddress)
        {
            return new RefreshToken()
            {
                Id = Guid.NewGuid(),
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                Expires = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };
        }
    }
}
