using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.Modules.Identity.Infrastructure.EF.Data;

namespace TranspoLink.Modules.Identity.Application.Services
{
    public class AuditLogService:IAuditService
    {
        private readonly ApplicationIdentityDbContext db;

        public AuditLogService(ApplicationIdentityDbContext db)
        {
            this.db = db;
        }


        /// <summary>
        ///   This is used to log information on every ecagion performed by the user, such as login, logout, password change, role assignment, etc. This will help us to track user activities and also to investigate any security incidents.
        ///   And also opeartions performed by admins as well
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="action"></param>
        /// <param name="resource"></param>
        /// <param name="detail"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public async Task LogAsync(Guid? userId,string action,string resource,string? detail=null, string? ip=null)
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                Resource = resource,
                Detail = detail,
                IpAddress = ip,
                Timestamp = DateTime.UtcNow
            };

            await db.AuditLogs.AddAsync(log);
            await db.SaveChangesAsync();

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="page"></param>
        /// <param name="pgSize"></param>
        /// <returns></returns>
        public async Task<List<AuditLogDto>> GetByUserAsync(Guid id,int page,int pgSize)
        {
            return await  db.AuditLogs.Where(x => x.UserId == id)
                .OrderByDescending(x => x.Timestamp)
                .Skip((page - 1) * pgSize)
                .Take(pgSize)
                .Select(p => new AuditLogDto
                {
                    Id = p.Id,
                    UserId=p.UserId != null ? p.UserId: null,
                    Action= p.Action,
                    Resource = p.Resource,
                    Detail= p.Detail,
                    IpAddress= p.IpAddress,
                    Timestamp= p.Timestamp
                }).ToListAsync();


        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        public async Task<List<AuditLogDto>> GetAllAsync(int page, int pageSize)
        {
            return await db.AuditLogs
                .AsNoTracking()
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    UserId = a.UserId != null ? a.UserId: null,
                    Action = a.Action,
                    Resource = a.Resource,
                    Detail = a.Detail,
                    IpAddress = a.IpAddress,
                    Timestamp = a.Timestamp
                })
                .ToListAsync();
        }


    }
}
