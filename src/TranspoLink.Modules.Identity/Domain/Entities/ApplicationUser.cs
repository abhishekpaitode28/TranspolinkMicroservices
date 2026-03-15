
using Microsoft.AspNetCore.Identity;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Identity.Domain.Entities
{
    public class ApplicationUser:IdentityUser<Guid>
    {
        public string FullName { get; set; }

        public UserRole Role { get; set; }

        public bool isActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<RefreshToken> RefreshTokens { get; set; }
    }
}
