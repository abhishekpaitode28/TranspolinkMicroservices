using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class CreateRouteRequestDto
    {
        public Guid OperatorID { get; set; }
        public string Type { get; set; } = string.Empty;
        public string StartPoint { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;

        // We default to Active, so the user doesn't have to send it
        public StatusType Status { get; set; } = StatusType.Active;
    }
}
