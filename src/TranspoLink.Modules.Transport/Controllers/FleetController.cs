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
    public class FleetController : ControllerBase
    {
        private readonly IFleetRepository _service;

        public FleetController(IFleetRepository service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetFleets();
            return Ok(result);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetFleetById(id);

            if (!result.Success)
            {
                return NotFound(result); // Returns 404 with your custom error message
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFleetRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AddFleet(request);

            if (!result.Success) return BadRequest(result);

            // 201 Created: Provides the 'Location' header pointing to GetById
            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPost]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteFleet(id);

            if (!result.Success)
            {
                // This triggers if the vehicle has active assignments (your Restrict rule)
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost]
        [Route("{id:Guid}/update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFleetRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateFleet(id, request);

            if (!result.Success)
            {
                // Returns 404 if the ID doesn't exist in the DB
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}
