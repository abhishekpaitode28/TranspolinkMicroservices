using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;
using TranspoLink.Modules.Compliance.Infrastructure.EF;

namespace TranspoLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComplianceController : ControllerBase
{
	private readonly IDbContextFactory<ComplianceDbContext> _contextFactory;

	// Injecting the Factory directly into the Controller
	public ComplianceController(IDbContextFactory<ComplianceDbContext> contextFactory)
	{
		_contextFactory = contextFactory;
	}

	// FEATURE: Get All Audit History
	[HttpGet]
	public async Task<ActionResult<List<ComplianceRecord>>> GetHistory()
	{
		using var context = await _contextFactory.CreateDbContextAsync();
		var history = await context.ComplianceRecords.ToListAsync();
		return Ok(history);
	}

	// FEATURE: Get Specific Audit by ID
	[HttpGet("{id:Guid}")]
	public async Task<ActionResult<ComplianceRecord>> GetById(Guid id)
	{
		using var context = await _contextFactory.CreateDbContextAsync();
		var record = await context.ComplianceRecords.FindAsync(id);

		if (record == null) return NotFound();
		return Ok(record);
	}
}