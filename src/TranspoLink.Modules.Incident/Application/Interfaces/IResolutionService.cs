using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Incident.Application.Interfaces;

public interface IResolutionService
{
	Task<ApiResponse<ResolutionDto>> CreateResolutionAsync(Guid incidentId, CreateResolutionDto dto);

	Task<ApiResponse<List<ResolutionDto>>> GetResolutionsByIncidentAsync(Guid incidentId);

	Task<ApiResponse<ResolutionDto>> GetResolutionByIdAsync(Guid id);

	Task<ApiResponse<ResolutionDto>> UpdateResolutionAsync(Guid id, UpdateResolutionDto dto);

	Task<ApiResponse<ResolutionDto>> UpdateResolutionStatusAsync(Guid id, UpdateResolutionStatusDto dto);
}