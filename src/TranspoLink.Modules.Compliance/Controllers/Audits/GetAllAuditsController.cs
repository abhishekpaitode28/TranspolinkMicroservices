using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TranspoLink.Modules.Compliance.Controllers.Audits
{
    [ApiController]
    [Route("api/audits")]
    [Authorize]
    public class GetAllAuditsController : ControllerBase
    {
        private readonly IComplianceService _service;
        public GetAllAuditsController(IComplianceService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Compliance")]
        public async Task<IActionResult> Handle()
        {
            var results = await _service.GetAllAuditsAsync();
            return Ok(results);
        }
    }
}
