using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.SharedKernel.Constants;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Controllers
{   
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleRepository _service;

        public ScheduleController(IScheduleRepository service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("getScheduleById/{id:Guid}")]
        public async Task<IActionResult> GetScheduleById(Guid id)
        {
            var result = await _service.GetScheduleByIdAsync(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("create-schedule")]
        [Authorize(Policy = AppConstants.PolicyOperator)]
        public async Task<IActionResult> Create([FromBody] CreateScheduleRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _service.CreateScheduleAsync(request);
            if (!result.Success)
            {
              
                return NotFound(result);
            }
         
            return CreatedAtAction(nameof(GetScheduleById), new { id = result.Data?.Id }, result);
        }

       
        [HttpDelete("delete-schedule/{id}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteScheduleAsync(id);

            if (!result.Success)
            {
                return NotFound(result); 
            }

            return Ok(result); 
        }


        [HttpGet("get-schedules")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllSchedulesAsync();



            
            return Ok(result);


        }

        [HttpGet("route/{routeId:guid}")]
        public async Task<IActionResult> GetByRouteId(Guid routeId)
        {
            var result = await _service.GetSchedulesByRouteIdAsync(routeId);

          
            return Ok(result);
        }

        [HttpPut("update-schedule/{id}")]
        [Authorize(Policy = AppConstants.PolicyOperator)]
        public async Task<IActionResult> UpdateSchedule(Guid id, [FromBody] UpdateScheduleRequestDto request)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(ApiResponse<ScheduleDto>.Fail("Update Failed", ["Invalid Schedule ID."]));
            }

            var result = await _service.UpdateScheduleAsync(id, request);

            if (!result.Success)
            {
                
                return BadRequest(result);
            }

            return Ok(result);
        }







    }
}
