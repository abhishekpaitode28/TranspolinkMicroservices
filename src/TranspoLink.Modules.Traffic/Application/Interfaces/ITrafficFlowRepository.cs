using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Traffic.Application.Interfaces
{
	public interface ITrafficFlowRepository
	{
		Task<ApiResponse<TrafficFlowDto>> GetLatestFlowBySegmentAsync(Guid segmentId);

		Task<ApiResponse<IEnumerable<TrafficFlowDto>>> GetFlowBySegmentAsync(Guid id, DateTime? date);

		Task<ApiResponse<IEnumerable<TrafficFlowDto>>> GetFlowHistoryAsync(TrafficFlowFilterDto values);

		Task<ApiResponse<TrafficFlowDto>> RecordFlowAsync(CreateTrafficFlowDto values);

	}
}
