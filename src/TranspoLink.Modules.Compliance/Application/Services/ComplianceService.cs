using TranspoLink.Modules.Compliance.Entities;

public class ComplianceService : IComplianceService
{
	private readonly IComplianceRepository _repo;

	public ComplianceService(IComplianceRepository repo)
	{
		_repo = repo;
	}
	public async Task<AuditDto?> GetAuditsAsync(Guid id)
	{
		// 1. Repo does the DB work (using .Include to get the relationship)
		var audit = await _repo.GetByIdWithRecordsAsync(id);

		if (audit == null) return null;

		// 2. Set the entity data into the DTO
		return new AuditDto
		{
			Id = audit.Id,
			OfficerId = audit.OfficerId,
			Scope = audit.Scope,
			Findings = audit.Findings,
			Status = audit.Status.ToString(),
			AuditDate = audit.AuditDate,
			// Mapping the relationship records
			Records = audit.ComplianceRecords.Select(r => new ComplianceRecordDto
			{
				Id = r.Id,
				Result = r.Result.ToString(),
				Type = r.Type,
				Notes = r.Notes
			}).ToList()
		};
	}
	public async Task<List<AuditDto>> GetAllAuditsAsync()
	{
		var audits = await _repo.GetAllWithRecordsAsync();

		// Set data into DTO including the relationship
		return audits.Select(static a => new AuditDto
		{
			Id = a.Id,
			OfficerId = a.OfficerId,
			Scope = a.Scope,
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
		}).ToList();
	}
	public async Task<AuditDto?> UpdateAuditAsync(Guid id, UpdateAuditRequest request)
	{
		// 1. Get the existing object from the repository
		var audit = await _repo.GetByIdAsync(id);

		if (audit == null) return null;

		// 2. Update the entity properties
		audit.Findings = request.Findings;
		audit.Status = (TranspoLink.SharedKernel.Enums.StatusType)request.Status;
		audit.UpdatedAt = DateTime.UtcNow; // From your BaseEntity

		// 3. Tell repo to do the DB operation
		_repo.Update(audit);
		await _repo.SaveAsync();

		// 4. Set that into DTO and return to controller
		return new AuditDto
		{
			Id = audit.Id,
			OfficerId = audit.OfficerId,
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

		return new AuditDto
		{
			Id = audit.Id,
			OfficerId = audit.OfficerId,
			Status = audit.Status.ToString()
		};
	}
}
