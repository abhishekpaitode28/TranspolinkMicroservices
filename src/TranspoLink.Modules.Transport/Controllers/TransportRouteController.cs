using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.SharedKernel.Response;


namespace TranspoLink.Modules.Transport.Controllers
{    
    [ApiController]
    [Route("api/[controller]")]
    public class TransportRouteController : ControllerBase
    {
        private readonly ITransportRepository _service;

        public TransportRouteController(ITransportRepository service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoutes()
        {
            var routes = await _service.GetRoutesAsync();
            return Ok(routes);
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetRouteById(Guid id){
            var route = await _service.GetRouteByIdAsync(id);
            return Ok(route);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRouteRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AddRouteAsync(request);

            // 201 Created is the best practice for POST
            return CreatedAtAction(nameof(GetRouteById), new { id = result.Data?.OperatorID }, result);
        }


        [HttpPost]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteRouteAsync(id);

            if (!result.Success)
            {
                // If it wasn't found, return 404
                return NotFound(result);
            }

            // Return 200 OK with the success message
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]

        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRouteRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _service.UpdateRouteAsync(id, request);
            if (!result.Success)
            {
                // If it wasn't found, return 404
                return NotFound(result);
            }
            // Return 200 OK with the updated route
            return Ok(result);

        }



        }
}
