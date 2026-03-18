using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Services;

namespace TranspoLink.Api.Controllers.Compliance
{
	[ApiController]
	[Route("api/compliance-records")]
	public class CreateComplianceRecordController : ControllerBase
	{
		private readonly IComplianceRecordService _service;

		public CreateComplianceRecordController(IComplianceRecordService service)
		{
			_service = service;
		}

		[HttpPost]
		public async Task<IActionResult> Handle([FromBody] NewComplianceRecordRequest request)
		{
			// Controller calls the service to create the record
			var result = await _service.CreateRecordAsync(request);

			// Returns the Response DTO
			return Ok(result);
		}
	}
}