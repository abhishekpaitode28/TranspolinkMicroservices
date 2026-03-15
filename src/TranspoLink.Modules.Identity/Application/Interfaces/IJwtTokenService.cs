using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Domain.Entities;

namespace TranspoLink.Modules.Identity.Application.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> GenerateToken(ApplicationUser user);

        RefreshToken GetRefreshToken();
    }
}
