using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using TranspoLink.Modules.Compliance.Application.Services;

namespace TranspoLink.Api.Controllers.Compliance

{

    [ApiController]

    [Route("api/compliance-records")]

    [Authorize]

    public class GetRecordsByAuditController : ControllerBase

    {

        private readonly IComplianceRecordService _service;

        public GetRecordsByAuditController(IComplianceRecordService service)

        {

            _service = service;

        }

        [HttpGet("audit/{auditId:Guid}")]

        [Authorize(Roles = "Admin,Compliance")]

        public async Task<IActionResult> Handle(Guid auditId)

        {

            var results = await _service.GetRecordsByAuditAsync(auditId);

            return Ok(results);

        }

    }

}
