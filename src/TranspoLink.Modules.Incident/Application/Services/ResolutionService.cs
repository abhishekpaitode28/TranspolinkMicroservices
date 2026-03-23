using AutoMapper;
using TranspoLink.SharedKernel.Interfaces;
using TranspoLink.SharedKernel.Response;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Application.Interfaces;
using IncidentEntity = TranspoLink.Modules.Incident.Domain.Entities.Incident;
using ResolutionEntity = TranspoLink.Modules.Incident.Domain.Entities.Resolution;

namespace TranspoLink.Modules.Incident.Application.Services;

public class ResolutionService : IResolutionService
{
	private readonly IRepository<IncidentEntity> _incidentRepo;
	private readonly IRepository<ResolutionEntity> _resolutionRepo;
	private readonly IMapper _mapper;
	private readonly ICurrentUserService _currentUser;

	public ResolutionService(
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

	public async Task<ApiResponse<ResolutionDto>> CreateResolutionAsync(
		Guid incidentId, CreateResolutionDto dto)
	{
		var incident = await _incidentRepo.GetByIdAsync(incidentId);
		if (incident == null)
			return ApiResponse<ResolutionDto>.Fail("Incident not found.");

		var entity = _mapper.Map<ResolutionEntity>(dto);
		entity.IncidentId = incidentId;
		entity.OfficerId = _currentUser.UserId;

		await _resolutionRepo.AddAsync(entity);

		var result = _mapper.Map<ResolutionDto>(entity);
		return ApiResponse<ResolutionDto>.Ok(result, "Resolution created successfully.");
	}

	public async Task<ApiResponse<List<ResolutionDto>>> GetResolutionsByIncidentAsync(Guid incidentId)
	{
		var incident = await _incidentRepo.GetByIdAsync(incidentId);
		if (incident == null)
			return ApiResponse<List<ResolutionDto>>.Fail("Incident not found.");

		var resolutions = (await _resolutionRepo.FindAsync(r => r.IncidentId == incidentId))
			.OrderByDescending(r => r.Date)
			.ToList();

		var result = _mapper.Map<List<ResolutionDto>>(resolutions);
		return ApiResponse<List<ResolutionDto>>.Ok(result, "Resolutions fetched successfully.");
	}

	public async Task<ApiResponse<ResolutionDto>> GetResolutionByIdAsync(Guid id)
	{
		var entity = await _resolutionRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<ResolutionDto>.Fail("Resolution not found.");

		var result = _mapper.Map<ResolutionDto>(entity);
		return ApiResponse<ResolutionDto>.Ok(result, "Resolution fetched successfully.");
	}

	public async Task<ApiResponse<ResolutionDto>> UpdateResolutionAsync(Guid id, UpdateResolutionDto dto)
	{
		var entity = await _resolutionRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<ResolutionDto>.Fail("Resolution not found.");

		_mapper.Map(dto, entity);
		await _resolutionRepo.UpdateAsync(entity);

		var result = _mapper.Map<ResolutionDto>(entity);
		return ApiResponse<ResolutionDto>.Ok(result, "Resolution updated successfully.");
	}

	public async Task<ApiResponse<ResolutionDto>> UpdateResolutionStatusAsync(
	Guid id, UpdateResolutionStatusDto dto)
	{
		var entity = await _resolutionRepo.GetByIdAsync(id);
		if (entity == null)
			return ApiResponse<ResolutionDto>.Fail("Resolution not found.");

		entity.Status = dto.Status;
		await _resolutionRepo.UpdateAsync(entity);

		var result = _mapper.Map<ResolutionDto>(entity);
		return ApiResponse<ResolutionDto>.Ok(result, "Resolution status updated successfully.");
	}
}