 
using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Reporting.Domain.Entities
{
    public class Report : BaseEntity
    {
        public string Scope { get; set; } = string.Empty;

        public string Metrics { get; set; } = string.Empty;

        public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
    }
}


