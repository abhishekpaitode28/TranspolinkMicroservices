using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TranspoLink.Api.Controllers.Audits
{
    [ApiController]
    [Route("api/audits")]
    [Authorize]
    public class UpdateAuditController : ControllerBase
    {
        private readonly IComplianceService _service;
        public UpdateAuditController(IComplianceService service) => _service = service;

        [HttpPut("{id:Guid}")]
        [Authorize(Roles = "Admin,Compliance")]
        public async Task<IActionResult> Handle(Guid id, [FromBody] UpdateAuditRequest request)
        {
            var result = await _service.UpdateAuditAsync(id, request);
            return result == null ? NotFound() : Ok(result);
        }
    }
}
