using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Application.Interfaces;
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.Modules.Traffic.Infrastructure.Data;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Traffic.Application.Services
{
	public class RoadSegmentService : IRoadSegmentRepository
	{
		private readonly TrafficFlowMonitoringDbContext _context;
		private readonly IMapper _mapper;
		public RoadSegmentService(IMapper mapper, TrafficFlowMonitoringDbContext context)
		{
			_mapper = mapper;
			_context = context;
		}

		// 1.
		public async Task<ApiResponse<IEnumerable<RoadSegmentDto>>> GetAllAsync()
		{
			var roadSegmentDomain = await _context.RoadSegments.ToListAsync();
			var ans =  _mapper.Map<IEnumerable<RoadSegmentDto>>(roadSegmentDomain);
			return ApiResponse<IEnumerable<RoadSegmentDto>>.Ok(ans, "Road Segments retrieved successfully");
		}

		// 2.
		public async Task<ApiResponse<RoadSegmentIdDto>> GetByIdAsync(Guid id)
		{
			var roadSegmentDomain = await _context.RoadSegments
				.FirstOrDefaultAsync(r => r.Id == id);

			if (roadSegmentDomain == null)
			{
				return new ApiResponse<RoadSegmentIdDto>
				{
					Success = false,
					Message = "Road segment not found",
					Data = null
				};
			}

			var ans = _mapper.Map<RoadSegmentIdDto>(roadSegmentDomain);

			return new ApiResponse<RoadSegmentIdDto>
			{
				Success = true,
				Message = "Road segment retrieved successfully",
				Data = ans
			};
		}


		// 3.
		public async Task<ApiResponse<RoadSegmentDto>> CreateNewAsync(RoadSegmentDto values)
		{
			var domainValue = _mapper.Map<RoadSegment>(values);

			await _context.RoadSegments.AddAsync(domainValue);
			await _context.SaveChangesAsync();

			var dto = _mapper.Map<RoadSegmentDto>(domainValue);

			return new ApiResponse<RoadSegmentDto>
			{
				Success = true,
				Message = "Road segment created successfully",
				Data = dto
			};
		}


		// 4.
		public async Task<ApiResponse<RoadSegmentIdDto>> UpdateDataAsync(Guid id, RoadSegmentIdDto values)
		{
			var existingSegment = await _context.RoadSegments.FirstOrDefaultAsync(s => s.Id == id);

			if (existingSegment == null)
			{
				return new ApiResponse<RoadSegmentIdDto>
				{
					Success = false,
					Message = "Road segment not found",
					Data = null
				};
			}

			existingSegment.Location = values.Location;
			existingSegment.Length = values.Length;
			existingSegment.Status = values.Status;

			await _context.SaveChangesAsync();

			var dto = _mapper.Map<RoadSegmentIdDto>(existingSegment);

			return new ApiResponse<RoadSegmentIdDto>
			{
				Success = true,
				Message = "Road segment updated successfully",
				Data = dto
			};
		}

	}
}
