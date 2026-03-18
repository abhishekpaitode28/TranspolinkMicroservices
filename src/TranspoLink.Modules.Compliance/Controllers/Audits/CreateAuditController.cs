using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Services;

namespace TranspoLink.Api.Controllers.Audits
{
	[ApiController]
	[Route("api/audits")]
	public class CreateAuditController : ControllerBase
	{
		private readonly IComplianceService _service;
		public CreateAuditController(IComplianceService service) => _service = service;

		[HttpPost]
		public async Task<IActionResult> Handle([FromBody] CreateAuditRequest request)
		{
			var result = await _service.CreateAuditAsync(request);
			return CreatedAtRoute("GetAuditById", new { id = result.Id }, result);
		}
	}
}