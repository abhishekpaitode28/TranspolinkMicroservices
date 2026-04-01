using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using TranspoLink.Modules.Compliance.Application.Services;

namespace TranspoLink.Api.Controllers.Compliance

{

    [ApiController]

    [Route("api/compliance-records")]

    [Authorize]

    public class DeleteComplianceRecordController : ControllerBase

    {

        private readonly IComplianceRecordService _service;

        public DeleteComplianceRecordController(IComplianceRecordService service)

        {

            _service = service;

        }

        [HttpDelete("{id:Guid}")]

        [Authorize(Roles = "Admin,Compliance")]

        public async Task<IActionResult> Handle(Guid id)

        {

            var success = await _service.DeleteRecordAsync(id);

            if (!success)

            {

                return NotFound(new { Message = "Record not found" });

            }

            return Ok(new { Message = "Compliance record deleted successfully" });

        }

    }

}
