using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class CreateAssignmentRequestDto
    {
        [Required(ErrorMessage = "FleetID is required to make an assignment.")]
        public Guid FleetID { get; set; }

        [Required(ErrorMessage = "ScheduleID is required to make an assignment.")]
        public Guid ScheduleID { get; set; }

    }
}
