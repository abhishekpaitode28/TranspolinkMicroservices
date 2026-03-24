using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Traffic.Application.Interfaces
{
	public interface IRoadSegmentRepository
	{
		Task<ApiResponse<IEnumerable<RoadSegmentDto>>> GetAllAsync();
		Task<ApiResponse<RoadSegmentIdDto>> GetByIdAsync(Guid id);
		Task<ApiResponse<RoadSegmentDto>> CreateNewAsync(RoadSegmentDto values);
		Task<ApiResponse<RoadSegmentIdDto>> UpdateDataAsync(Guid id, RoadSegmentIdDto values);
	}
}