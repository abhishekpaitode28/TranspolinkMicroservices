using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Domain.Enums;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Incident.Application.Interfaces;

public interface IIncidentService
{
	Task<ApiResponse<IncidentDto>> CreateIncidentAsync(CreateIncidentDto dto);
	Task<ApiResponse<PagedResult<IncidentDto>>> GetAllIncidentsAsync(
	int page, int pageSize, IncidentType? type, IncidentStatus? status);

	Task<ApiResponse<IncidentDto>> GetIncidentByIdAsync(Guid id);

	Task<ApiResponse<IncidentDto>> UpdateIncidentAsync(Guid id, UpdateIncidentDto dto);

	Task<ApiResponse<bool>> DeleteIncidentAsync(Guid id);

	Task<ApiResponse<IncidentDto>> UpdateIncidentStatusAsync(Guid id, UpdateIncidentStatusDto dto);

	Task<ApiResponse<PagedResult<IncidentDto>>> GetMyIncidentsAsync(Guid reporterId, int page, int pageSize);

	Task<ApiResponse<IncidentStatisticsDto>> GetIncidentStatisticsAsync();
}