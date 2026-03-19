using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public UserInfoDto User { get; set; } = default!;
    }
}
