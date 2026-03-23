using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;

namespace TranspoLink.Modules.Transport.Controllers
{   
    [ApiController]
    [Route("api/[controller]")]
    public class FleetAssignmentController : ControllerBase
    {
        private readonly IFleetAssignmentRepository _service;

        public FleetAssignmentController(IFleetAssignmentRepository service)
        {
            _service = service;
        }

       
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssignmentRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AssignVehicleAsync(request);

            if (!result.Success) return BadRequest(result);

            // 201 Created: Link to the specific schedule assignment
            return CreatedAtAction(nameof(GetByScheduleId), new { scheduleId = result.Data?.ScheduleID }, result);
        }

        // 2. GET BY SCHEDULE: api/FleetAssignment/schedule/{scheduleId}
        [HttpGet("schedule/{scheduleId:guid}")]
        public async Task<IActionResult> GetByScheduleId(Guid scheduleId)
        {
            var result = await _service.GetAssignmentByScheduleIdAsync(scheduleId);

            if (!result.Success) return NotFound(result);

            return Ok(result);
        }

        // 3. GET BY FLEET: api/FleetAssignment/fleet/{fleetId}
        [HttpGet("fleet/{fleetId:guid}")]
        public async Task<IActionResult> GetByFleetId(Guid fleetId)
        {
            var result = await _service.GetAssignmentsByFleetIdAsync(fleetId);
            return Ok(result);
        }

        // 4. DELETE: api/FleetAssignment/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.RemoveAssignmentAsync(id);

            if (!result.Success) return NotFound(result);

            return Ok(result);
        }

        [HttpPatch("{id:guid}/start")]
        public async Task<IActionResult> StartTrip(Guid id)
        {
            var result = await _service.StartTripAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("{id:guid}/complete")]
        public async Task<IActionResult> CompleteTrip(Guid id)
        {
            var result = await _service.CompleteTripAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPatch("{id:guid}/delay/{minutes:int}")]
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
