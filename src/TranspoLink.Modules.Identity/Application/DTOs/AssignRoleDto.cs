using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
   public class AssignRoleDto
    {
        [Required]
        public UserRole Role { get; set; }
    }
}
