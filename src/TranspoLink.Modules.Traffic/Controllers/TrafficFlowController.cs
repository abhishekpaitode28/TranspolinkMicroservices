using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Application.Interfaces;

namespace TranspoLink.Modules.Traffic.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TrafficFlowController : ControllerBase
	{
		private readonly ITrafficFlowRepository _service;
		public TrafficFlowController(ITrafficFlowRepository service)
		{
			_service = service;
		}

		// 1. GET TRAFFIC FLOWS OF A SEGMENT
		[HttpGet("segment/{id}")]		
		public async Task<IActionResult> GetBySegment(Guid id, [FromQuery] DateTime? date)
		{
			var result = await _service.GetFlowBySegmentAsync(id, date);
			
			if(result == null)
			{
				return NotFound($"No Road Segment found with ID : {id}");
			}

			return Ok(result);
		}

		// 2. GET LATEST TRAFFIC FLOWS
		[HttpGet("segment/{id}/latest")]
		public async Task<IActionResult> GetLatest(Guid id)
		{
			var result = await _service.GetLatestFlowBySegmentAsync(id);

			if (result == null)
			{
				return NotFound($"No traffic data with Road Segment id {id} found.");
			}

			return Ok(result);
		}

		// 3. GET ALL THE HISTORY
		[HttpGet("history")]
		public async Task<IActionResult> GetHistory([FromQuery] TrafficFlowFilterDto filter)
		{
			var result = await _service.GetFlowHistoryAsync(filter);
			return Ok(result);
		}

		// 4. POST THE DATA FOR TRAFFIC FLOW
		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateTrafficFlowDto dto)
		{
			var createdFlow = await _service.RecordFlowAsync(dto);

			if (!createdFlow.Success || createdFlow.Data == null)
				return BadRequest(createdFlow.Message);

			return Created("", createdFlow.Data.Id);
		}
	}
}
