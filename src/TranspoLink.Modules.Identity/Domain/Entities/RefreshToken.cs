using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Identity.Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }

        public string Token { get; set; }

        public DateTime Expires { get; set; }

        public string? RevokedReason { get; set; }
        public bool IsRevoked { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public string CreatedByIp { get; set; } = default!;
        public Guid UserId { get; set; }  

        public ApplicationUser User { get; set; }



        public bool IsExpired => DateTime.UtcNow >= Expires;
        public bool IsActive => !IsRevoked && !IsExpired;

        public void Revoke(string reason)
        {
            IsRevoked = true;
            RevokedReason = reason;
        }


    }
}
