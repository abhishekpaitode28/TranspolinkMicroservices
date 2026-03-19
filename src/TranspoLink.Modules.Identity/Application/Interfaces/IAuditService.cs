using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Application.DTOs;

namespace TranspoLink.Modules.Identity.Application.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(Guid? userId, string action, string resource, string? detail = null, string? ip = null);
        Task<List<AuditLogDto>> GetByUserAsync(Guid userId, int page, int pageSize);
        Task<List<AuditLogDto>> GetAllAsync(int page, int pageSize);
    }
}
