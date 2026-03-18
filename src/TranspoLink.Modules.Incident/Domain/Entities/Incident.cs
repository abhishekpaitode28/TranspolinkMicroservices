//using TranspoLink.SharedKernel.Entities;

//namespace TranspoLink.Modules.Incident;
//public class Incident : BaseEntity
//{
//    // ReporterID is a Logical Link to User Module's GUID
//    public Guid ReporterId { get; set; }
//    public string Type { get; set; } // Accident, Breakdown, Roadblock
//    public string Location { get; set; }
//    public DateTime Date { get; set; }
//    public string Status { get; set; }

//    // Navigation property for local module only
//    public virtual ICollection<Resolution> Resolutions { get; set; }
//}
