using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.SharedKernel.Constants;

namespace TranspoLink.Modules.Transport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FleetAssignmentController : ControllerBase
    {
        private readonly IFleetAssignmentRepository _service;

        public FleetAssignmentController(IFleetAssignmentRepository service)
        {
            _service = service;
        }


        [HttpPost("create-assignment")]
        [Authorize(Policy = AppConstants.PolicyOperator)]
        public async Task<IActionResult> Create([FromBody] CreateAssignmentRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AssignVehicleAsync(request);

            if (!result.Success) return BadRequest(result);

            
            return CreatedAtAction(nameof(GetByScheduleId), new { scheduleId = result.Data?.ScheduleID }, result);
        }

        
        [HttpGet("get-assignmentByScheduleId/{scheduleId:guid}")]
        public async Task<IActionResult> GetByScheduleId(Guid scheduleId)
        {
            var result = await _service.GetAssignmentByScheduleIdAsync(scheduleId);

            if (!result.Success) return NotFound(result);

            return Ok(result);
        }


        [HttpGet("get-assignmentByfleetId/{fleetId:guid}")]
        public async Task<IActionResult> GetByFleetId(Guid fleetId)
        {
            var result = await _service.GetAssignmentsByFleetIdAsync(fleetId);
            return Ok(result);
        }

        [HttpDelete("delete-assignment/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyOperator)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.RemoveAssignmentAsync(id);

            if (!result.Success) return NotFound(result);

            return Ok(result);
        }

        [HttpPatch("start-trip/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyOfficerOrAbove)]
        public async Task<IActionResult> StartTrip(Guid id)
        {
            var result = await _service.StartTripAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("complete-trip/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyOfficerOrAbove)]
        public async Task<IActionResult> CompleteTrip(Guid id)
        {
            var result = await _service.CompleteTripAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("delay/{minutes:int}/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyOfficerOrAbove)]
        public async Task<IActionResult> ReportDelay(Guid id, int minutes)
        {
            var result = await _service.ReportDelayAsync(id, minutes);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("live-dashboard")]
        public async Task<IActionResult> GetLiveDashboard()
        {
            var result = await _service.GetActiveFleetAsync();
            return Ok(result);
        }
    }
}
