using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
    public class ChangePasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; } = default!;

        [Required, MinLength(8)]
        public string NewPassword { get; set; } = default!;
    }
}
