using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class CreateFleetRequestDto
    {
        public Guid OperatorID { get; set; }
        public string? VehicleType { get; set; }
        public decimal Capacity { get; set; }

        // Using the Enum directly allows Swagger to show a dropdown of options
        public StatusType Status { get; set; }
    }
}
