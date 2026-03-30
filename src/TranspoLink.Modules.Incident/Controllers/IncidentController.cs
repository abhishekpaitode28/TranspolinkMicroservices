using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Application.Interfaces;
using TranspoLink.Modules.Incident.Domain.Enums;

namespace TranspoLink.Modules.Incident.Controllers;

[ApiController]
[Route("api/incidents")]
[Authorize]
public class IncidentController : ControllerBase
{
	private readonly IIncidentService _incidentService;

	public IncidentController(IIncidentService incidentService)
	{
		_incidentService = incidentService;
	}

	// #1 — Citizen & TrafficOfficer can report incidents
	[HttpPost]
	[Authorize(Roles = "Citizen,TrafficOfficer")]
	public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentDto dto)
	{
		var response = await _incidentService.CreateIncidentAsync(dto);
		if (!response.Success)
			return BadRequest(response);
		return CreatedAtAction(nameof(CreateIncident), new { id = response.Data!.Id }, response);
	}

	// #2 — TrafficOfficer & Admin can view all incidents
	[HttpGet]
	[Authorize(Roles = "TrafficOfficer,Admin")]
	public async Task<IActionResult> GetAllIncidents(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 10,
		[FromQuery] IncidentType? type = null,
		[FromQuery] IncidentStatus? status = null)
	{
		var response = await _incidentService.GetAllIncidentsAsync(page, pageSize, type, status);
		if (!response.Success)
			return BadRequest(response);
		return Ok(response);
	}

	// #8 — Admin only
	[HttpGet("statistics")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> GetIncidentStatistics()
	{
		var response = await _incidentService.GetIncidentStatisticsAsync();
		return Ok(response);
	}

	// #7 — Citizen sees their own reports
	[HttpGet("my-reports")]
	[Authorize(Roles = "Citizen")]
	public async Task<IActionResult> GetMyIncidents(
		[FromQuery] int page = 1,
		[FromQuery] int pageSize = 10)
	{
		var userId = Guid.Parse(User.FindFirst("userId")?.Value ?? string.Empty);
		var response = await _incidentService.GetMyIncidentsAsync(userId, page, pageSize);
		if (!response.Success)
			return BadRequest(response);
		return Ok(response);
	}

	// #3 — All authenticated users
	[HttpGet("{id:guid}")]
	[Authorize]
	public async Task<IActionResult> GetIncidentById(Guid id)
	{
		var response = await _incidentService.GetIncidentByIdAsync(id);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}

	// #4 — TrafficOfficer only
	[HttpPut("{id:guid}")]
	[Authorize(Roles = "TrafficOfficer")]
	public async Task<IActionResult> UpdateIncident(Guid id, [FromBody] UpdateIncidentDto dto)
	{
		var response = await _incidentService.UpdateIncidentAsync(id, dto);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}

	// #5 — Admin only
	[HttpDelete("{id:guid}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> DeleteIncident(Guid id)
	{
		var response = await _incidentService.DeleteIncidentAsync(id);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}

	// #6 — TrafficOfficer only
	[HttpPatch("{id:guid}/status")]
	[Authorize(Roles = "TrafficOfficer")]
	public async Task<IActionResult> UpdateIncidentStatus(Guid id, [FromBody] UpdateIncidentStatusDto dto)
	{
		var response = await _incidentService.UpdateIncidentStatusAsync(id, dto);
		if (!response.Success)
			return NotFound(response);
		return Ok(response);
	}
}