using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Application.Services;
using TranspoLink.Modules.Identity.Infrastructure.Services;
using TranspoLink.SharedKernel.Constants;
using TranspoLink.SharedKernel.Enums;
using TranspoLink.SharedKernel.Interfaces;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Identity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly ICurrentUserService currUser;
        private readonly IAuditService auditService;

        public UsersController(IUserService userService, ICurrentUserService currUser, IAuditService auditService)
        {
            this.userService = userService;
            this.currUser = currUser;
            this.auditService = auditService;
        }

        private void EnsureAdminOrSelf(Guid userId)
        {
            var isAdmin = currUser.Role == UserRole.Admin.ToString();
            //it checks if the current user is trying to access their own data or if they are an admin. If neither condition is true, it throws an UnauthorizedAccessException, preventing unauthorized access to other users' data.
            if (currUser.UserId != userId && !isAdmin)
            {
                throw new UnauthorizedAccessException("You are not authorized to perform this action.");
            }

        }

        //thiis  method is checkimg that the user is trying to access their own data. If the user is trying to access data that does not belong to them, it throws an UnauthorizedAccessException, preventing unauthorized access.
        private void EnsureSelf(Guid id)
        {
            if (currUser.UserId != id)
            {
                throw new UnauthorizedAccessException("You are not authorized to perform this action.");
            }
        }

        [HttpGet("Get-Users")]
        [Authorize(Policy = AppConstants.PolicyOfficerOrAbove)]

        public async Task<IActionResult> GetAll(int page = 1, int pgSize = 10)
        {
            var data = await userService.GetAllAsync(page, pgSize);
            return Ok(ApiResponse<PagedResult<UserInfoDto>>.Ok(data, "Users retreived successfully"));
        }

        [HttpGet("Get-UserById/{id:Guid}")]
        [Authorize(Policy = AppConstants.PolicyOfficerOrAbove)]

        public async Task<IActionResult> GetById(Guid id)
        {
            var data = await userService.GetByIdAsync(id);
            return Ok(ApiResponse<UserInfoDto>.Ok(data, "User retreived successfully"));
        }

        [HttpPost("Create-User")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]

        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var data = await userService.CreateUserAsync(dto, currUser.UserId, currUser.IpAddress);
            return Created(string.Empty, ApiResponse<UserInfoDto>.Ok(data, "User created successfully"));
        }


        /// <summary>
        ///  thiss updation of information can be done the user or the amdin
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("Update-User/{id:Guid}")]

        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateProfileDto dto)
        {
            EnsureAdminOrSelf(id);
            var data = await userService.UpdateProfileAsync(id, dto, currUser.IpAddress);
            return Ok(ApiResponse<UserInfoDto>.Ok(data, "User updated successfully"));
        }


        /// <summary>
        ///   Changes the password for the specified user.
        /// </summary>
        /// <param name="id">The unique identifier of the user whose password is to be changed.</param>
        /// <param name="dto">An object containing the current and new password information.</param>
        /// <returns>An HTTP 200 response indicating that the password was changed successfully.</returns>
        [HttpPut("ChnagePassword/{id:Guid}")]
        public async Task<IActionResult> ChangePassword(Guid id, [FromBody] ChangePasswordDto dto)
        {
            EnsureSelf(id);

            await userService.ChangePasswordAsync(id, dto, currUser.IpAddress);
            return Ok(ApiResponse<string>.Ok(null!, "Password changed successfully"));
        }


        /// <summary>
        ///  this can only be doone by admin 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("AssignRole/{id:Guid}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]

        public async Task<IActionResult> AssignRole(Guid id, [FromBody] AssignRoleDto dto)
        {
            var data = await userService.AssignRoleAsync(id, dto.Role, currUser.UserId, currUser.IpAddress);
            return Ok(ApiResponse<UserInfoDto>.Ok(data, "Role assigned successfully"));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [HttpPost("activate/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]
        public async Task<IActionResult> Activate(Guid id)
        {
            await userService.ActivateAsync(id,currUser.UserId,currUser.IpAddress);
            return Ok(ApiResponse<object>.Ok(null!, "User activated successfully."));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("Deactivate-User/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]

        public async Task<IActionResult> DeactivateUser([FromRoute] Guid id)
        {
            await userService.DeactivateAsync(id, currUser.UserId, currUser.IpAddress);
            return Ok(ApiResponse<string>.Ok(null!, "User deactivated successfully"));

        }

        [HttpGet("{id:guid}/audit-logs-by-id")]
        [Authorize(Policy = AppConstants.PolicyCompliance)]
        public async Task<IActionResult> GetAuditLogs(
        Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var data = await auditService.GetByUserAsync(id, page, pageSize);
            return Ok(ApiResponse<List<AuditLogDto>>.Ok(data, "Audit logs retrieved successfully."));
        }

        [HttpGet("get-all/audit-logs")]
        [Authorize(Policy = AppConstants.PolicyCompliance)]
        public async Task<IActionResult> GetAllAuditLog( [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var data = await auditService.GetAllAsync(page,pageSize);
            return Ok(ApiResponse<List<AuditLogDto>>.Ok(data, "Audit logs retrieved successfully."));
        }


    }
}
