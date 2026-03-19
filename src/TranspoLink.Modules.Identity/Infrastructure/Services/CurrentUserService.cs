using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using Microsoft.AspNetCore.Http;
using TranspoLink.SharedKernel.Constants;
using TranspoLink.SharedKernel.Interfaces;
using static System.Net.WebRequestMethods;

namespace TranspoLink.Modules.Identity.Infrastructure.Services
{
    public class CurrentUserService:ICurrentUserService
    {
        private readonly IHttpContextAccessor http;

        public CurrentUserService(IHttpContextAccessor http)
        {
            this.http = http;
        }


        private ClaimsPrincipal User => http.HttpContext?.User ?? new ClaimsPrincipal();

        public Guid UserId
        {
            get
            {
                var val = User?.FindFirstValue(AppConstants.JwtClaimUserId);
                return val is null ? Guid.Empty:(Guid.TryParse(val, out var g) ? g : Guid.Empty);
            }

        }

        public Guid UserGuid
        {
            get
            {
                var val = User?.FindFirstValue(AppConstants.JwtClaimUserId);
                return val is null ? Guid.Empty : (Guid.TryParse(val, out var g) ? g : Guid.Empty);
            }
        }

        public string Role => User?.FindFirstValue(AppConstants.JwtClaimRole) ?? string.Empty;
        public string Email => User?.FindFirstValue(AppConstants.JwtClaimEmail) ?? string.Empty;
        public string Name => User?.FindFirstValue(AppConstants.JwtClaimName) ?? string.Empty;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

        public string IpAddress =>
       http.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
