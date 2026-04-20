namespace TranspoLink.Modules.Compliance.Application.DTOs
{
	public class TransportInfoDto
	{
		public Guid OperatorID { get; set; }  // ← matches "operatorID"
		public string Type { get; set; } = string.Empty;
		public string StartPoint { get; set; } = string.Empty;
		public string Endpoint { get; set; } = string.Empty;  // ← matches "endpoint"
		public int Status { get; set; }
	}
}