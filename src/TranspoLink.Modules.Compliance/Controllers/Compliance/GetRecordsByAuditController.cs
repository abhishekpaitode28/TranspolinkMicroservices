using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Compliance.Application.Services;

namespace TranspoLink.Api.Controllers.Compliance
{
	[ApiController]
	[Route("api/compliance-records")]
	public class GetRecordsByAuditController : ControllerBase
	{
		private readonly IComplianceRecordService _service;

		public GetRecordsByAuditController(IComplianceRecordService service)
		{
			_service = service;
		}

		[HttpGet("audit/{auditId:Guid}")]
		public async Task<IActionResult> Handle(Guid auditId)
		{
			// Controller calls the service to filter records by the Audit relationship
			var results = await _service.GetRecordsByAuditAsync(auditId);

			return Ok(results);
		}
	}
}