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
    public class FleetController : ControllerBase
    {
        private readonly IFleetRepository _service;

        public FleetController(IFleetRepository service)
        {
            _service = service;
        }


        [HttpGet("get-fleet")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetFleets();
            return Ok(result);
        }


        [HttpGet("get-fleetbyId/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetFleetById(id);

            if (!result.Success)
            {
                return NotFound(result); 
            }

            return Ok(result);
        }

        [HttpPost("create-fleet")]
        [Authorize(Policy = AppConstants.PolicyOperator)]
        public async Task<IActionResult> Create([FromBody] CreateFleetRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AddFleet(request);

            if (!result.Success) return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        
        [HttpDelete("delete-fleet/{id:Guid}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteFleet(id);

            if (!result.Success)
            {

                return BadRequest(result);
            }

            return Ok(result);
        }

        
        [HttpPut("update-fleet/{id:Guid}")]
        [Authorize(Policy = AppConstants.PolicyOperator)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFleetRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateFleet(id, request);

            if (!result.Success)
            {
               
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}
