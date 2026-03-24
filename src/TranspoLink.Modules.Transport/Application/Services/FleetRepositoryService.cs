using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.Modules.Transport.Infrastructure.EF.Data;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Services
{
    public class FleetRepositoryService : IFleetRepository
    {
        private readonly TransportDbContext _context;
        private readonly IMapper _mapper;

        public FleetRepositoryService(TransportDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ApiResponse<FleetDto>> AddFleet(CreateFleetRequestDto request)
        {
            var fleet = _mapper.Map<Fleet>(request);

            // 2. Set Server-side properties
            fleet.Id = Guid.NewGuid();
            fleet.CreatedAt = DateTime.UtcNow;

            // 3. Save to DB
            _context.Fleets.Add(fleet);
            await _context.SaveChangesAsync();

            // 4. Map back to DTO for the response
            var result = _mapper.Map<FleetDto>(fleet);

            return ApiResponse<FleetDto>.Ok(result, "Vehicle added to fleet successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteFleet(Guid id)
        {// We Include FleetAssignments to check if we are allowed to delete
            var fleet = await _context.Fleets
                .Include(f => f.FleetAssignments)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fleet == null)
            {
                return ApiResponse<bool>.Fail("Not Found", [$"Fleet {id} not found."]);
            }

            // SAFETY CHECK: This respects your 'Restrict' delete requirement
            if (fleet.FleetAssignments != null && fleet.FleetAssignments.Any())
            {
                return ApiResponse<bool>.Fail("Delete Restricted",
                    ["This vehicle is currently assigned to a schedule and cannot be deleted. Remove assignments first."]);
            }

            _context.Fleets.Remove(fleet);
            await _context.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Vehicle removed from fleet.");
        }

        public async Task<ApiResponse<FleetDto>> GetFleetById(Guid id)
        {
            var fleet = await _context.Fleets
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fleet == null)
            {
                return ApiResponse<FleetDto>.Fail("Not Found", [$"Fleet with ID {id} does not exist."]);
            }

            var result = _mapper.Map<FleetDto>(fleet);
            return ApiResponse<FleetDto>.Ok(result);
        }

        public async Task<ApiResponse<IEnumerable<FleetDto>>> GetFleets()
        {
            var fleets = await _context.Fleets
                 .AsNoTracking()
                 .ToListAsync();

            var result = _mapper.Map<IEnumerable<FleetDto>>(fleets);
            return ApiResponse<IEnumerable<FleetDto>>.Ok(result, "Fleets retrieved successfully.");
        }

        public async Task<ApiResponse<bool>> UpdateFleet(Guid id, UpdateFleetRequestDto request)
        {
            var existingFleet = await _context.Fleets.FindAsync(id);

            if (existingFleet == null)
            {
                return ApiResponse<bool>.Fail("Not Found", [$"Cannot update. Fleet {id} not found."]);
            }

            // Map the request values onto the existing entity
            _mapper.Map(request, existingFleet);
            existingFleet.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Fleet updated successfully.");
        }
    }
}
