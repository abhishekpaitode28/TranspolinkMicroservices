using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.SharedKernel.Enums;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Identity.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserInfoDto> GetByIdAsync(Guid userId);

        Task<PagedResult<UserInfoDto>> GetAllAsync(int page, int pageSize);
        Task<UserInfoDto> CreateUserAsync(CreateUserDto dto, Guid adminId, string ip);
        Task<UserInfoDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto, string ip);
        Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto, string ip);
        Task<UserInfoDto> AssignRoleAsync(Guid targetId, UserRole role, Guid adminId, string ip);
        Task ActivateAsync(Guid targetId, Guid adminId, string ip);
        Task DeactivateAsync(Guid targetId, Guid adminId, string ip);
    }
}
