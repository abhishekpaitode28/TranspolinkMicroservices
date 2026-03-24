using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Transport.Domain.Entities
{
    public class FleetAssignment : BaseEntity
    {
       public Guid FleetID { get; set; }

       [ForeignKey("FleetID")]
       public Fleet? Fleet { get; set; }

       public Guid ScheduleID { get; set; }

       [ForeignKey("ScheduleID")]
       public Schedule? Schedule { get; set; }
    }
}
