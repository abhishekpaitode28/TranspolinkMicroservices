using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
    public class CreateUserDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = default!;

        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required, MinLength(8)]
        public string Password { get; set; } = default!;

        [Required, Phone]
        public string PhoneNumber { get; set; } = default!;

        [Required]
        public UserRole Role { get; set; }
    }
}
