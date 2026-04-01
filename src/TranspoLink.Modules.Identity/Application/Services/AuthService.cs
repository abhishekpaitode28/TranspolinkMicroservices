using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.Modules.Identity.Infrastructure.EF.Data;
using TranspoLink.SharedKernel.Enums;
using TranspoLink.SharedKernel.Exceptions;

namespace TranspoLink.Modules.Identity.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ApplicationIdentityDbContext db;
        private readonly IJwtTokenService tokenService;
        private readonly IAuditService logService;

        public AuthService(UserManager<ApplicationUser> userManager, ApplicationIdentityDbContext db,
            IJwtTokenService tokenService, IAuditService logService)
        {
            this.userManager = userManager;
            this.db = db;
            this.tokenService = tokenService;
            this.logService = logService;
        }


        private async Task<AuthResponseDto> TokenIssuerAsync(ApplicationUser user, string ipAddress)
        {
            var accessToken = await tokenService.GenerateAccessToken(user);

            var refreshToken = tokenService.GenerateRefreshToken(ipAddress);

            refreshToken.UserId = user.Id;

            await db.RefreshTokens.AddAsync(refreshToken);

            await db.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = refreshToken.Expires,
                User = new UserInfoDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Phone = user.PhoneNumber,
                    Role = user.Role.ToString(),
                    IsActive = user.isActive
                }
            };

        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string ipAddress)
        {
            var existsingUser = await userManager.FindByEmailAsync(dto.Email);

            if (existsingUser != null)
            {
                throw new ValidationException("Email is already in registered.");
            }

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Role = UserRole.Citizen,
                isActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(newUser, dto.Password);

            if (!result.Succeeded)
            {
                throw new ValidationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(newUser, newUser.Role.ToString());
            await logService.LogAsync(newUser.Id, "User Registered", "User", $"New user registered with email {newUser.Email}", ipAddress);

            return await TokenIssuerAsync(newUser, ipAddress);
        }



        /////<summary>
        ///  login user and issue access token and refresh token
        //// <summary>
        ///

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            
            if (user == null)
            {
                throw new ValidationException("Invalid email or password.");
            }

            
            if (await userManager.IsLockedOutAsync(user))
            {
                await logService.LogAsync(user.Id, "Account Locked", "Auth",
                    $"User account with email {user.Email} is locked out", ipAddress);
                throw new ForbiddenException("Account is locked. Please try again later.");
            }

           
            if (!user.isActive)
            {
                throw new ForbiddenException("Account is inactive. Please contact support.");
            }

            
            if (!await userManager.CheckPasswordAsync(user, dto.Password))
            {
                await userManager.AccessFailedAsync(user);
                await logService.LogAsync(user.Id, "Failed Login Attempt", "Auth",
                    $"Failed login attempt for email {user.Email}", ipAddress);
                throw new ValidationException("Invalid email or password.");
            }

            // Step 5: Success — reset counter and issue token
            await userManager.ResetAccessFailedCountAsync(user);
            await logService.LogAsync(user.Id, "User Logged In", "Auth",
                $"User with email {user.Email} logged in successfully", ipAddress);

            return await TokenIssuerAsync(user, ipAddress);
        }

        /// <summary>
        /// refresh access token using refresh token
        /// </summary>  
        /// 


        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string ipAddress)
        {
            var exists = await db.RefreshTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Token == refreshToken)
                ?? throw new NotFoundException("Invalid refresh Token");

            if (!exists.IsActive)
            {
                throw new ForbiddenException("Refresh token is no longer valid.");
            }

            if (!exists.User.isActive)
            {
                throw new ForbiddenException("User account is inactive. Please contact support.");
            }


            exists.Revoke("Revoked and new token is being generated");

            db.RefreshTokens.Update(exists);

            await logService.LogAsync(exists.User.Id, "Token updatd", "Auth", null, ipAddress);

            return await TokenIssuerAsync(exists.User, ipAddress);

        }

        /// <summary>
        ///   revoking the token
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>

        public async Task RevokeTokenAsync(string refreshToken, string ipAddress)
        {

            var exists = await db.RefreshTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Token == refreshToken)
                ?? throw new NotFoundException("Invalid refresh Token");

            if (!exists.IsActive)
            {
                throw new ForbiddenException("Refresh token is already revoked");
            }

            exists.Revoke("user logged out");
            db.RefreshTokens.Update(exists);
            await db.SaveChangesAsync();

            await logService.LogAsync(exists.Id, "LOGOUT", "Auth", null, ipAddress);
        }

        ////
        ///    revoke all tokens!!!!
        /////
        ///

        public async Task LogoutAllAsync(Guid userId, string ipAddress)
        {
            var tokens=await db.RefreshTokens
                .Where(t => t.UserId==userId && !t.IsRevoked)
                .ToListAsync();

            foreach(var token in tokens)
            {
                token.Revoke("User logged out from all devices");
            }

            db.RefreshTokens.UpdateRange(tokens);

            await db.SaveChangesAsync();

            await logService.LogAsync(userId, "LOGOUT ALL", "Auth", null, ipAddress);

        }
    }
}