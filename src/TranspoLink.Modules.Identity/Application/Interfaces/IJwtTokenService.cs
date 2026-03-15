using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Domain.Entities;

namespace TranspoLink.Modules.Identity.Application.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> GenerateAccessToken(ApplicationUser user);
        RefreshToken GenerateRefreshToken(string ipAddress);
    }
}
