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

        public bool IsExpired => DateTime.UtcNow >= Expires;

        public bool IsRevoked { get; set; }

        public string UserId { get; set; }  

        public ApplicationUser User { get; set; }


    }
}
