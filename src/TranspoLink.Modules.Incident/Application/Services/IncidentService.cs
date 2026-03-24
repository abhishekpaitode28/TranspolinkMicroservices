
using AutoMapper;
using TranspoLink.SharedKernel.Interfaces;
using TranspoLink.SharedKernel.Response;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Application.Interfaces;
using TranspoLink.Modules.Incident.Domain.Enums;
using IncidentEntity = TranspoLink.Modules.Incident.Domain.Entities.Incident;
using ResolutionEntity = TranspoLink.Modules.Incident.Domain.Entities.Resolution;

namespace TranspoLink.Modules.Incident.Application.Services;

public class IncidentService : IIncidentService
{
	private readonly IRepository<IncidentEntity> _incidentRepo;
	private readonly IRepository<ResolutionEntity> _resolutionRepo;
	private readonly IMapper _mapper;
	private readonly ICurrentUserService _currentUser;

	public IncidentService(
		IRepository<IncidentEntity> incidentRepo,
		IRepository<ResolutionEntity> resolutionRepo,
		IMapper mapper,
		ICurrentUserService currentUser)
	{
		_incidentRepo = incidentRepo;
		_resolutionRepo = resolutionRepo;
		_mapper = mapper;
		_currentUser = currentUser;
	}

	// API #1 — POST /api/incidents
	public async Task<ApiResponse<IncidentDto>> CreateIncidentAsync(CreateIncidentDto dto)
	{
		var entity = _mapper.Map<IncidentEntity>(dto);
		entity.ReporterId = _currentUser.UserId;

		await _incidentRepo.AddAsync(entity);
		var result = _mapper.Map<IncidentDto>(entity);
		return ApiResponse<IncidentDto>.Ok(result, "Incident reported successfully.");
	}

	public async Task<ApiResponse<PagedResult<IncidentDto>>> GetAllIncidentsAsync(
	int page, int pageSize, IncidentType? type, IncidentStatus? status)
	{
		var all = await _incidentRepo.FindAsync(i =>
			(!type.HasValue || i.Type == type.Value) &&
			(!status.HasValue || i.Status == status.Value));

		var ordered = all.OrderByDescending(i => i.Date).ToList();
		var totalCount = ordered.Count;

		var items = ordered
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToList();

		var result = new PagedResult<IncidentDto>
		{
			Items = _mapper.Map<List<IncidentDto>>(items),
			TotalCount = totalCount,
			Page = page,
			PageSize = pageSize
		};

		return ApiResponse<PagedResult<IncidentDto>>.Ok(result, "Incidents fetched successfully.");
	}

	public async Task<ApiResponse<IncidentDto>> GetIncidentByIdAsync(Guid id)
	{
		var entity = await _incidentRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<IncidentDto>.Fail("Incident not found.");

		var result = _mapper.Map<IncidentDto>(entity);
		return ApiResponse<IncidentDto>.Ok(result, "Incident fetched successfully.");
	}

	public async Task<ApiResponse<IncidentDto>> UpdateIncidentAsync(Guid id, UpdateIncidentDto dto)
	{
		var entity = await _incidentRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<IncidentDto>.Fail("Incident not found.");

		_mapper.Map(dto, entity);
		await _incidentRepo.UpdateAsync(entity);

		var result = _mapper.Map<IncidentDto>(entity);
		return ApiResponse<IncidentDto>.Ok(result, "Incident updated successfully.");
	}

	public async Task<ApiResponse<bool>> DeleteIncidentAsync(Guid id)
	{
		var entity = await _incidentRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<bool>.Fail("Incident not found.");

		var resolutions = await _resolutionRepo.FindAsync(r => r.IncidentId == id);
		foreach (var resolution in resolutions)
		{
			await _resolutionRepo.DeleteAsync(resolution);
		}

		await _incidentRepo.DeleteAsync(entity);
		return ApiResponse<bool>.Ok(true, "Incident deleted successfully.");
	}

	public async Task<ApiResponse<IncidentDto>> UpdateIncidentStatusAsync(Guid id, UpdateIncidentStatusDto dto)
	{
		var entity = await _incidentRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<IncidentDto>.Fail("Incident not found.");

		entity.Status = dto.Status;
		await _incidentRepo.UpdateAsync(entity);

		var result = _mapper.Map<IncidentDto>(entity);
		return ApiResponse<IncidentDto>.Ok(result, "Incident status updated successfully.");
	}

	public async Task<ApiResponse<PagedResult<IncidentDto>>> GetMyIncidentsAsync(
	Guid reporterId, int page, int pageSize)
	{
		var all = await _incidentRepo.FindAsync(i => i.ReporterId == reporterId);
		var ordered = all.OrderByDescending(i => i.Date).ToList();
		var totalCount = ordered.Count;

		var items = ordered
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToList();

		var result = new PagedResult<IncidentDto>
		{
			Items = _mapper.Map<List<IncidentDto>>(items),
			TotalCount = totalCount,
			Page = page,
			PageSize = pageSize
		};

		return ApiResponse<PagedResult<IncidentDto>>.Ok(result, "Your incidents fetched successfully.");
	}

	public async Task<ApiResponse<IncidentStatisticsDto>> GetIncidentStatisticsAsync()
	{
		var all = (await _incidentRepo.GetAllAsync()).ToList();

		var stats = new IncidentStatisticsDto
		{
			TotalIncidents = all.Count,
			ByType = all
				.GroupBy(i => i.Type.ToString())
				.Select(g => new TypeCountDto { Type = g.Key, Count = g.Count() })
				.ToList(),
			ByStatus = all
				.GroupBy(i => i.Status.ToString())
				.Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
				.ToList()
		};

		return ApiResponse<IncidentStatisticsDto>.Ok(stats, "Incident statistics fetched successfully.");
	}
}
