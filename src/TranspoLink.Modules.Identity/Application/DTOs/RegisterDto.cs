using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public int PhoneNumber { get; set; }    
    }
}
