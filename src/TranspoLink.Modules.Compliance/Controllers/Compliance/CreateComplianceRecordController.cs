using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Services;

namespace TranspoLink.Api.Controllers.Compliance
{
    [ApiController]
    [Route("api/compliance-records")]
    [Authorize]
    public class CreateComplianceRecordController : ControllerBase
    {
        private readonly IComplianceRecordService _service;

        public CreateComplianceRecordController(IComplianceRecordService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Compliance")]
        public async Task<IActionResult> Handle([FromBody] NewComplianceRecordRequest request)
        {

            var result = await _service.CreateRecordAsync(request);


            return Ok(result);
        }
    }
}
