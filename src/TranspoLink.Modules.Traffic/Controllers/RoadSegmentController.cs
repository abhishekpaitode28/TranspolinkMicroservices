using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Application.Interfaces;

namespace TranspoLink.Modules.Traffic.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class RoadSegmentController : ControllerBase
	{
		private readonly IRoadSegmentRepository _service;

		public RoadSegmentController(IRoadSegmentRepository service)
		{
			_service = service;
		}

		// 1. ROUTE FOR GETTING ALL THE AVAILABLE ROAD SEGMENT /api/RoadSegment
		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			return Ok(await _service.GetAllAsync());
		}

		// 2. ROUTE AS PER THE ROUTE ID  GET /api/RoadSegment/{id}
		[HttpGet]
		[Route("{id}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var roadSegment = await _service.GetByIdAsync(id);

			if (roadSegment == null)
			{
				return NotFound();
			}

			return Ok(roadSegment);
		}

		// 3. TO CREATE A NEW ROAD SEGMENT /api/RoadSegment
		[HttpPost]
		public async Task<IActionResult> CreateNew([FromBody] RoadSegmentDto values)
		{
			var result = await _service.CreateNewAsync(values);

			if (!result.Success || result.Data == null)
				return BadRequest(result.Message);

			return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result.Data);
		}

		// 4. UPDATE STATUS PUT /api/RoadSegment/{id}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateSegment(Guid id, [FromBody] RoadSegmentIdDto values)
		{
			var result = await _service.UpdateDataAsync(id, values);

			if (result == null)
			{
				return NotFound($"Road Segement with Id {id} not found");
			}

			return Ok(result);
		}

	}
}