using Microsoft.AspNetCore.Http;
using TranspoLink.Modules.Compliance.Application.Interfaces;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Entities;

public class ComplianceService : IComplianceService
{
	private readonly IComplianceRepository _repo;
	private readonly IIdentityServiceClient _identityClient;
	private readonly IHttpContextAccessor _httpContextAccessor;

	public ComplianceService(
		IComplianceRepository repo,
		IIdentityServiceClient identityClient,
		IHttpContextAccessor httpContextAccessor)
	{
		_repo = repo;
		_identityClient = identityClient;
		_httpContextAccessor = httpContextAccessor;
	}

	// ── Helper: extract JWT token from current request ────────────────────────
	private string GetToken()
	{
		return _httpContextAccessor.HttpContext?
			.Request.Headers["Authorization"]
			.ToString()
			.Replace("Bearer ", "")
			?? string.Empty;
	}

	// ── Helper: enrich AuditDto with officer name and role ────────────────────
	private async Task<(string Name, string Role)> GetOfficerInfoAsync(Guid officerId)
	{
		var token = GetToken();
		var officer = string.IsNullOrEmpty(token)
			? null
			: await _identityClient.GetUserByIdAsync(officerId, token);

		return (officer?.FullName ?? "Unknown", officer?.Role ?? "Unknown");
	}

	public async Task<AuditDto?> GetAuditsAsync(Guid id)
	{
		var audit = await _repo.GetByIdWithRecordsAsync(id);
		if (audit == null) return null;

		// Call Identity service to get officer details
		var (officerName, officerRole) = await GetOfficerInfoAsync(audit.OfficerId);

		return new AuditDto
		{
			Id = audit.Id,
			OfficerId = audit.OfficerId,
			OfficerName = officerName,      // ← from Identity service
			OfficerRole = officerRole,      // ← from Identity service
			Scope = audit.Scope,
			Findings = audit.Findings,
			Status = audit.Status.ToString(),
			AuditDate = audit.AuditDate,
			Records = audit.ComplianceRecords.Select(r => new ComplianceRecordDto
			{
				Id = r.Id,
				EntityId = r.EntityId,
				Result = r.Result.ToString(),
				Type = r.Type,
				Notes = r.Notes
			}).ToList()
		};
	}

	public async Task<List<AuditDto>> GetAllAuditsAsync()
	{
		var audits = await _repo.GetAllWithRecordsAsync();
		var token = GetToken();
		var result = new List<AuditDto>();

		foreach (var a in audits)
		{
			// Call Identity service once per officer
			var officer = string.IsNullOrEmpty(token)
				? null
				: await _identityClient.GetUserByIdAsync(a.OfficerId, token);

			result.Add(new AuditDto
			{
				Id = a.Id,
				OfficerId = a.OfficerId,
				OfficerName = officer?.FullName ?? "Unknown",
				OfficerRole = officer?.Role ?? "Unknown",
				Scope = a.Scope,
				Findings = a.Findings,
				Status = a.Status.ToString(),
				AuditDate = a.AuditDate,
				Records = a.ComplianceRecords.Select(r => new ComplianceRecordDto
				{
					Id = r.Id,
					EntityId = r.EntityId,
					Type = r.Type,
					Result = r.Result.ToString(),
					Notes = r.Notes
				}).ToList()
			});
		}

		return result;
	}

	public async Task<AuditDto?> UpdateAuditAsync(Guid id, UpdateAuditRequest request)
	{
		var audit = await _repo.GetByIdAsync(id);
		if (audit == null) return null;

		audit.Findings = request.Findings;
		audit.Status = (TranspoLink.SharedKernel.Enums.StatusType)request.Status;
		audit.UpdatedAt = DateTime.UtcNow;

		_repo.Update(audit);
		await _repo.SaveAsync();

		var (officerName, officerRole) = await GetOfficerInfoAsync(audit.OfficerId);

		return new AuditDto
		{
			Id = audit.Id,
			OfficerId = audit.OfficerId,
			OfficerName = officerName,
			OfficerRole = officerRole,
			Scope = audit.Scope,
			Findings = audit.Findings,
			Status = audit.Status.ToString(),
			AuditDate = audit.AuditDate
		};
	}

	public async Task<AuditDto> CreateAuditAsync(CreateAuditRequest request)
	{
		var audit = new Audit
		{
			Id = Guid.NewGuid(),
			OfficerId = request.OfficerId,
			Scope = request.Scope,
			Status = (TranspoLink.SharedKernel.Enums.StatusType)request.Status,
			AuditDate = DateTime.UtcNow,
			CreatedAt = DateTime.UtcNow
		};

		await _repo.AddAsync(audit);
		await _repo.SaveAsync();

		var (officerName, officerRole) = await GetOfficerInfoAsync(audit.OfficerId);

		return new AuditDto
		{
			Id = audit.Id,
			OfficerId = audit.OfficerId,
			OfficerName = officerName,
			OfficerRole = officerRole,
			Status = audit.Status.ToString()
		};
	}
}