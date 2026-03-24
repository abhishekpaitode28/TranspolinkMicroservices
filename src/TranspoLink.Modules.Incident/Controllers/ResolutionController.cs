using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Application.Interfaces;

namespace TranspoLink.Modules.Incident.Controllers;

[ApiController]
[Route("api/incidents/{incidentId:guid}/resolutions")]
[Authorize]
public class ResolutionController : ControllerBase
{
	private readonly IResolutionService _resolutionService;

	public ResolutionController(IResolutionService resolutionService)
	{
		_resolutionService = resolutionService;
	}

	// #9 — TrafficOfficer only
	[HttpPost]
	[Authorize(Roles = "TrafficOfficer")]
	public async Task<IActionResult> CreateResolution(
		Guid incidentId, [FromBody] CreateResolutionDto dto)
	{
		var response = await _resolutionService.CreateResolutionAsync(incidentId, dto);
		if (!response.Success)
			return NotFound(response);
		return CreatedAtAction(nameof(CreateResolution), new { id = response.Data!.Id }, response);
	}

	// #10 — All authenticated users
	[HttpGet]
	[Authorize]
	public async Task<IActionResult> GetResolutionsByIncident(Guid incidentId)
	{
		var response = await _resolutionService.GetResolutionsByIncidentAsync(incidentId);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}

	// #11 — All authenticated users
	[HttpGet("/api/resolutions/{id:guid}")]
	[Authorize]
	public async Task<IActionResult> GetResolutionById(Guid id)
	{
		var response = await _resolutionService.GetResolutionByIdAsync(id);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}

	// #12 — TrafficOfficer only
	[HttpPut("/api/resolutions/{id:guid}")]
	[Authorize(Roles = "TrafficOfficer")]
	public async Task<IActionResult> UpdateResolution(Guid id, [FromBody] UpdateResolutionDto dto)
	{
		var response = await _resolutionService.UpdateResolutionAsync(id, dto);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}

	// #13 — TrafficOfficer only
	[HttpPatch("/api/resolutions/{id:guid}/status")]
	[Authorize(Roles = "TrafficOfficer")]
	public async Task<IActionResult> UpdateResolutionStatus(Guid id, [FromBody] UpdateResolutionStatusDto dto)
	{
		var response = await _resolutionService.UpdateResolutionStatusAsync(id, dto);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}
}