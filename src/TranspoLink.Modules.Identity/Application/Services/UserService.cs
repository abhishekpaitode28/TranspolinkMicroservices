using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.Modules.Identity.Infrastructure.EF.Data;
using TranspoLink.SharedKernel.Enums;
using TranspoLink.SharedKernel.Exceptions;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Identity.Application.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> manager;
        private readonly ApplicationIdentityDbContext context;
        private readonly IAuditService logService;

        public UserService(UserManager<ApplicationUser> manager, ApplicationIdentityDbContext context, IAuditService logService)
        {
            this.manager = manager;
            this.context = context;
            this.logService = logService;
        }

        private static UserInfoDto MapToDto(ApplicationUser u) => new()
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email!,
            Phone = u.PhoneNumber ?? string.Empty,
            Role = u.Role.ToString(),
            IsActive = u.isActive
        };

        public async Task<UserInfoDto> GetByIdAsync(Guid userId)
        {
            var user = await manager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException($"User with {userId} does not exists");

            return MapToDto(user);
        }

        public async Task<PagedResult<UserInfoDto>> GetAllAsync(int page, int pgSize)
        {
            var query = manager.Users.AsNoTracking().OrderBy(u => u.FullName);

            var totalCount = await query.CountAsync();
            var returnAbleItems = await query
                .Skip((page - 1) * pgSize)
                .Take(pgSize)
                .Select(items => MapToDto(items))
                .ToListAsync();

            return new PagedResult<UserInfoDto>
            {
                Items = returnAbleItems,
                TotalCount = totalCount,
                Page = page,
                PageSize = pgSize
            };
        }


        ///
     ////  this will be used by admin to create user with speciific roles
        ////

        public async Task<UserInfoDto> CreateUserAsync(CreateUserDto dto, Guid adminId, string ip)
        {
            var exists = await manager.FindByEmailAsync(dto.Email);

            if (exists != null)
            {
                throw new ConflictException($"User with email {dto.Email} already exists.");
            }

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email.Trim(),
                UserName = dto.Email.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Role = dto.Role,
                isActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await manager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                throw new Exception($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            await manager.AddToRoleAsync(user, dto.Role.ToString());

            await logService.LogAsync(adminId, "User Created", $"UserId={user.Id} role={user.Role}", ip);

            return MapToDto(user);
        }

        /// <summary>
        ///  This updation can be done by user himself or by admin
        /// </summary>
        /// <returns></returns>
        public async Task<UserInfoDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto, string ip)
        {
            var user = await manager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException($"User with {userId} does not exists");

            user.FullName = dto.FullName.Trim();
            user.PhoneNumber = dto.PhoneNumber.Trim();
            user.Email = dto.Email.Trim();

            var result = await manager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new ValidationExceptions($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            await logService.LogAsync(userId, "Profile Updated", $"UserId={user.Id} role={user.Role}", ip);

            return MapToDto(user);
        }

        /// <summary>
        ///         This will be used by user himself to change his password
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="dto"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto, string ip)
        {
            var user = await manager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException($"User with {userId} does not exists");

            var result = await manager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if(!result.Succeeded)
            {
                throw new ValidationExceptions($"Failed to change password: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            var activeSessiions= await context.RefreshTokens
                .Where(r=>r.UserId==userId && !r.IsRevoked)
                .ToListAsync();

            foreach(var token in activeSessiions)
            {
                token.Revoke("Password changed");
            }

            context.RefreshTokens.UpdateRange(activeSessiions);
            await context.SaveChangesAsync();

            await logService.LogAsync(userId, "Password Changed", $"UserId={user.Id} role={user.Role}", ip);
        }

        /// <summary>
        ///    This method is used to assign roles and it can be only done by admin!!
        /// </summary>
        /// <param name="targetId"></param>
        /// <param name="role"></param>
        /// <param name="adminId"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task<UserInfoDto> AssignRoleAsync(Guid targetId, UserRole role, Guid adminId, string ip)
        {
            var user= await manager.FindByIdAsync(targetId.ToString())
                ?? throw new NotFoundException($"User with {targetId} does not exists");

            var currentRoles = await manager.GetRolesAsync(user);

            await manager.RemoveFromRolesAsync(user, currentRoles);

            await manager.AddToRoleAsync(user, role.ToString());

            user.Role = role;

            await manager.UpdateAsync(user);

            await logService.LogAsync(adminId, "Role Assigned", $"UserId={user.Id} newRole={role}", ip);

            return MapToDto(user);

        }

        /// <summary>
        ///   this method is used to activate any user and this can be done only by any admin
        /// </summary>
        /// <param name="targetId"></param>
        /// <param name="adminId"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task ActivateAsync(Guid targetId, Guid adminId, string ip)
        {

            var user = await manager.FindByIdAsync(targetId.ToString())
                ?? throw new NotFoundException($"User with {targetId} does not exists");

            user.isActive = true;

            await manager.UpdateAsync(user);
            await logService.LogAsync(adminId, "User Activated", $"UserId={user.Id}", ip);

        }


        /// <summary>
        ///   this method is used to deactivate any user and this can be done only by any admin
        /// </summary>
        /// <param name="targetId"></param>
        /// <param name="adminId"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task DeactivateAsync(Guid targetId, Guid adminId, string ip)
        {

            var user = await manager.FindByIdAsync(targetId.ToString())
                ?? throw new NotFoundException($"User with {targetId} does not exists");

            user.isActive = false;

            await manager.UpdateAsync(user);
            await logService.LogAsync(adminId, "User Activated", $"UserId={user.Id}", ip);

        }

    }
}
