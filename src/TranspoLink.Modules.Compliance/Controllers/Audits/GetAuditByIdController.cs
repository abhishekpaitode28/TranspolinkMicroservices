using Microsoft.AspNetCore.Mvc;

namespace TranspoLink.Api.Controllers.Audits
{
	[ApiController]
	[Route("api/audits")]
	public class GetAuditByIdController : ControllerBase
	{
		private readonly IComplianceService _service;
		public GetAuditByIdController(IComplianceService service) => _service = service;

		[HttpGet("{id:Guid}", Name = "GetAuditById")]
		public async Task<IActionResult> Handle(Guid id)
		{
			var result = await _service.GetAuditsAsync(id);
			return result == null ? NotFound() : Ok(result);
		}
	}
}