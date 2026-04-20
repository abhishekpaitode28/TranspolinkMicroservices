using Microsoft.AspNetCore.Http;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Interfaces;
using TranspoLink.Modules.Compliance.Application.Services;
using TranspoLink.Modules.Compliance.Entities;
using TranspoLink.Modules.Compliance.Infrastructure.Repositories;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Compliance.Application.Services
{
	public class ComplianceRecordService : IComplianceRecordService
	{
		private readonly IComplianceRecordRepository _repo;
		private readonly IIncidentServiceClient _incidentClient;
		private readonly ITransportServiceClient _transportClient;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public ComplianceRecordService(
			IComplianceRecordRepository repo,
			IIncidentServiceClient incidentClient,
			ITransportServiceClient transportClient,
			IHttpContextAccessor httpContextAccessor)
		{
			_repo = repo;
			_incidentClient = incidentClient;
			_transportClient = transportClient;
			_httpContextAccessor = httpContextAccessor;
		}

		// ── Helper: extract JWT from current request ──────────────────────────
		private string GetToken() =>
			_httpContextAccessor.HttpContext?
				.Request.Headers["Authorization"]
				.ToString()
				.Replace("Bearer ", "")
			?? string.Empty;

		public async Task<ComplianceRecordResponseDto> CreateRecordAsync(
			NewComplianceRecordRequest request)
		{
			var record = new ComplianceRecord
			{
				Id = Guid.NewGuid(),
				AuditId = request.AuditId,
				EntityId = request.EntityId,
				Type = request.Type,
				Result = Enum.Parse<StatusType>(request.Result!),
				Notes = request.Notes,
				CreatedAt = DateTime.UtcNow
			};

			await _repo.AddAsync(record);
			await _repo.SaveChangesAsync();

			return new ComplianceRecordResponseDto
			{
				Id = record.Id,
				AuditId = record.AuditId!.Value,
				EntityId = record.EntityId,
				Type = record.Type,
				Result = record.Result.ToString(),
				Notes = record.Notes,
				Date = record.CreatedAt
			};
		}

		public async Task<List<ComplianceRecordDto>> GetRecordsByAuditAsync(Guid auditId)
		{
			var records = await _repo.GetByAuditIdAsync(auditId);
			var token = GetToken();
			var result = new List<ComplianceRecordDto>();

			foreach (var r in records)
			{
				var dto = new ComplianceRecordDto
				{
					Id = r.Id,
					EntityId = r.EntityId,
					Type = r.Type,
					Result = r.Result.ToString(),
					Notes = r.Notes
				};

				// ── Enrich based on Type ──────────────────────────────────────
				if (!string.IsNullOrEmpty(token))
				{
					// REPLACE WITH:
					if (r.Type?.ToLower() == "incident")
					{
						var incident = await _incidentClient
							.GetIncidentByIdAsync(r.EntityId, token);

						if (incident != null)
						{
							// Convert IncidentType int to readable string
							dto.IncidentType = incident.Type switch
							{
								0 => "Accident",
								1 => "Breakdown",
								2 => "Roadblock",
								_ => "Unknown"
							};

							dto.IncidentLocation = incident.Location;

							// Convert StatusType int using SharedKernel enum
							dto.IncidentStatus = ((StatusType)incident.Status).ToString();
						}
					}
					else if (r.Type?.ToLower() == "transport")
					{
						var route = await _transportClient
							.GetRouteByIdAsync(r.EntityId, token);

						if (route != null)
						{
							dto.RouteType = route.Type;
							dto.RouteStartPoint = route.StartPoint;
							dto.RouteEndPoint = route.Endpoint;  // ← Endpoint not EndPoint
							dto.RouteStatus = ((StatusType)route.Status).ToString();
						}
					}
				}

				result.Add(dto);
			}

			return result;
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