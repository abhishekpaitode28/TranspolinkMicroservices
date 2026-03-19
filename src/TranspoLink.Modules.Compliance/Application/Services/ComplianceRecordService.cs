using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Entities;
using TranspoLink.Modules.Compliance.Infrastructure.Repositories;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Compliance.Application.Services
{
	public class ComplianceRecordService : IComplianceRecordService
	{
		private readonly IComplianceRecordRepository _repo;

		// Repository is injected via constructor
		public ComplianceRecordService(IComplianceRecordRepository repo)
		{
			_repo = repo;
		}

		public async Task<ComplianceRecordResponseDto> CreateRecordAsync(NewComplianceRecordRequest request)
		{
			// 1. Create the Entity from the Request DTO
			var record = new ComplianceRecord
			{
				Id = Guid.NewGuid(), // From BaseEntity
				AuditId = request.AuditId,
				EntityId = request.EntityId,
				Type = request.Type,
				Result = Enum.Parse<StatusType>(request.Result!),
				Notes = request.Notes,
				CreatedAt = DateTime.UtcNow
			};

			// 2. Perform DB Operation via Repository
			await _repo.AddAsync(record);
			await _repo.SaveChangesAsync();

			// 3. Set the data into the Response DTO
			return new ComplianceRecordResponseDto
			{
				Id = record.Id,
				AuditId = record.AuditId.Value,
				EntityId = record.EntityId,
				Type = record.Type,
				Result = record.Result.ToString(),
				Notes = record.Notes,
				Date = record.CreatedAt
			};
		}

		public async Task<List<ComplianceRecordResponseDto>> GetRecordsByAuditAsync(Guid auditId)
		{
			// Fetch entities from Repo using the Audit relationship
			var records = await _repo.GetByAuditIdAsync(auditId);

			// Map list of entities to list of DTOs
			return records.Select(r => new ComplianceRecordResponseDto
			{
				Id = r.Id,
				AuditId = r.AuditId!.Value,
				EntityId = r.EntityId,
				Type = r.Type,
				Result = r.Result.ToString(),
				Notes = r.Notes,
				Date = r.CreatedAt
			}).ToList();
		}

		public async Task<bool> DeleteRecordAsync(Guid id)
		{
			var record = await _repo.GetByIdAsync(id);
			if (record == null) return false;

			_repo.Delete(record);
			await _repo.SaveChangesAsync();
			return true;
		}
	}
}