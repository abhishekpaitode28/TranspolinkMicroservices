using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Application.Interfaces;
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.Modules.Traffic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using TranspoLink.SharedKernel.Response;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Application.Services
{
	public class TrafficFlowService : ITrafficFlowRepository
	{
		private readonly TrafficFlowMonitoringDbContext _context;
		private readonly IMapper _mapper;

		public TrafficFlowService(TrafficFlowMonitoringDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;	
		}

		// 1.
		public async Task<ApiResponse<IEnumerable<TrafficFlowDto>>> GetFlowBySegmentAsync(Guid id, DateTime? date)
		{
			var segmentExists = await _context.RoadSegments.AnyAsync(s => s.Id == id);

			if (!segmentExists)
			{
				return new ApiResponse<IEnumerable<TrafficFlowDto>>
				{
					Success = false,
					Message = $"Road segment {id} not found",
					Data = null
				};
			}

			var query = _context.TrafficFlows.Where(s => s.RoadSegmentId == id);

			if (date.HasValue)
			{
				query = query.Where(f => f.ObservationDate.Date == date.Value.Date);
			}

			var flows = await query.OrderByDescending(f => f.ObservationDate).ToListAsync();

			var dtoList = _mapper.Map<IEnumerable<TrafficFlowDto>>(flows);

			return new ApiResponse<IEnumerable<TrafficFlowDto>>
			{
				Success = true,
				Message = "Traffic flows retrieved successfully",
				Data = dtoList
			};
		}


		// 2.
		public async Task<ApiResponse<TrafficFlowDto>> GetLatestFlowBySegmentAsync(Guid segmentId)
		{
			var segmentExists = await _context.RoadSegments.AnyAsync(s => s.Id == segmentId);

			if (!segmentExists)
			{
				return new ApiResponse<TrafficFlowDto>
				{
					Success = false,
					Message = $"Road segment {segmentId} not found",
					Data = null
				};
			}

			var latestFlow = await _context.TrafficFlows
				.Where(f => f.RoadSegmentId == segmentId)
				.OrderByDescending(f => f.ObservationDate)
				.FirstOrDefaultAsync();

			if (latestFlow == null)
			{
				return new ApiResponse<TrafficFlowDto>
				{
					Success = false,
					Message = "No traffic flow found for this segment",
					Data = null
				};
			}

			var dto = _mapper.Map<TrafficFlowDto>(latestFlow);

			return new ApiResponse<TrafficFlowDto>
			{
				Success = true,
				Message = "Latest traffic flow retrieved successfully",
				Data = dto
			};
		}

		// 3.
		public async Task<ApiResponse<IEnumerable<TrafficFlowDto>>> GetFlowHistoryAsync(TrafficFlowFilterDto values)
		{
			var query = _context.TrafficFlows.AsQueryable();

			if (values.RoadSegmentId.HasValue)
				query = query.Where(f => f.RoadSegmentId == values.RoadSegmentId.Value);

			if (values.StartDate.HasValue)
				query = query.Where(f => f.ObservationDate >= values.StartDate.Value);

			if (values.EndDate.HasValue)
				query = query.Where(f => f.ObservationDate <= values.EndDate.Value);

			if (!string.IsNullOrEmpty(values.Status))
				query = query.Where(f => f.Status.ToString() == values.Status);

			var items = await query.OrderByDescending(f => f.ObservationDate).ToListAsync();

			var dtoList = _mapper.Map<IEnumerable<TrafficFlowDto>>(items);

			return new ApiResponse<IEnumerable<TrafficFlowDto>>
			{
				Success = true,
				Message = "Traffic flow history retrieved successfully",
				Data = dtoList
			};
		}

		// 4.
		public async Task<ApiResponse<TrafficFlowDto>> RecordFlowAsync(CreateTrafficFlowDto values)
		{
			var segmentExists = await _context.RoadSegments.AnyAsync(s => s.Id == values.RoadSegmentId);

			if (!segmentExists)
			{
				return new ApiResponse<TrafficFlowDto>
				{
					Success = false,
					Message = $"Road Segment {values.RoadSegmentId} not found",
					Data = null
				};
			}

			var trafficFlow = _mapper.Map<TrafficFlow>(values);
			trafficFlow.Status = StatusType.Active;

			_context.TrafficFlows.Add(trafficFlow);
			await _context.SaveChangesAsync();

			var dto = _mapper.Map<TrafficFlowDto>(trafficFlow);

			return new ApiResponse<TrafficFlowDto>
			{
				Success = true,
				Message = "Traffic flow recorded successfully",
				Data = dto
			};
		}
	}
}
