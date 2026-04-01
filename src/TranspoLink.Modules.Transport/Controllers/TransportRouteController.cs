using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.SharedKernel.Constants;
using TranspoLink.SharedKernel.Response;


namespace TranspoLink.Modules.Transport.Controllers
{    
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransportRouteController : ControllerBase
    {
        private readonly ITransportRepository _service;

        public TransportRouteController(ITransportRepository service)
        {
            _service = service;
        }

        [HttpGet("get-routes")]
        
        public async Task<IActionResult> GetRoutes()
        {
            var routes = await _service.GetRoutesAsync();
            return Ok(routes);
        }


        [HttpGet]
        [Route("get-routeById/{id}")]
        public async Task<IActionResult> GetRouteById(Guid id){
            var route = await _service.GetRouteByIdAsync(id);
            return Ok(route);
        }


       
        [HttpPost("create-route")]
        [Authorize(Policy = AppConstants.PolicyOperator)] 
        public async Task<IActionResult> Create([FromBody] CreateRouteRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.AddRouteAsync(request);

           
            return CreatedAtAction(nameof(GetRouteById), new { id = result.Data?.OperatorID }, result);
        }

        



        [HttpDelete]          
        [Route("delete-route/{id:guid}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]

        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteRouteAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result); 
                              
        }



        [HttpPut]
        [Route("update-route/{id}")]
        [Authorize(Policy = AppConstants.PolicyAdmin)]

        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRouteRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _service.UpdateRouteAsync(id, request);
            if (!result.Success)
            {
              
                return NotFound(result);
            }
           
            return Ok(result);

        }



        }
}
