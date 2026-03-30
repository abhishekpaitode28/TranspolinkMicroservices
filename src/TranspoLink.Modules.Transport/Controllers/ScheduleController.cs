using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Controllers
{   
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleRepository _service;

        public ScheduleController(IScheduleRepository service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetScheduleById(Guid id)
        {
            var result = await _service.GetScheduleByIdAsync(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateScheduleRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _service.CreateScheduleAsync(request);
            if (!result.Success)
            {
                // If it wasn't found, return 404
                return NotFound(result);
            }
            // 201 Created is the best practice for POST
            return CreatedAtAction(nameof(GetScheduleById), new { id = result.Data?.Id }, result);
        }

        [HttpPost]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteScheduleAsync(id);

            if (!result.Success)
            {
                return NotFound(result); // Returns 404 if the ID doesn't exist
            }

            return Ok(result); // Returns 200 with the success message
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllSchedulesAsync();



            // Even if the list is empty, we return 200 OK with an empty array []
            return Ok(result);


        }

        [HttpGet("route/{routeId:guid}")]
        public async Task<IActionResult> GetByRouteId(Guid routeId)
        {
            var result = await _service.GetSchedulesByRouteIdAsync(routeId);

            // Even if no schedules exist for that route, we return 200 OK with an empty list
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSchedule(Guid id, [FromBody] UpdateScheduleRequestDto request)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<ScheduleDto>.Fail("Update Failed", ["Invalid Schedule ID."]));
            }

            var result = await _service.UpdateScheduleAsync(id, request);

            if (!result.Success)
            {
                // Returns 400 for validation errors or 404 if not found
                return BadRequest(result);
            }

            return Ok(result);
        }







    }
}
