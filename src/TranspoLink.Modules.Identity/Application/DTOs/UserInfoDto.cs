using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
    public class UserInfoDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Role { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
