using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.Modules.Transport.Application.Mappings;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.Modules.Transport.Infrastructure.EF.Data;
using TranspoLink.SharedKernel.Enums;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Services
{
    public class ScheduleRepositoryService : IScheduleRepository
    {

        private readonly TransportDbContext _context;
        private readonly IMapper _mapper;

        public ScheduleRepositoryService(TransportDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ApiResponse<ScheduleDto>> CreateScheduleAsync(CreateScheduleRequestDto request)
        {
            // Ensure the Route from your DB image exists
            var routeExists = await _context.TransportRoutes.AnyAsync(r => r.Id == request.TransportID);
            if (!routeExists)
            {
                return ApiResponse<ScheduleDto>.Fail("Creation Failed", [$"Route ID {request.TransportID} not found."]);
            }

            //  Map Request -> Entity
            var entity = _mapper.Map<Schedule>(request);

            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;

            // Persist directly to Context
            _context.Schedules.Add(entity);
            await _context.SaveChangesAsync();

            // Map back to DTO
            var result = _mapper.Map<ScheduleDto>(entity);
            return ApiResponse<ScheduleDto>.Ok(result, "Schedule created and linked to route successfully.");



        }

        public async Task<ApiResponse<bool>> DeleteScheduleAsync(Guid id)
        {
            var schedule = await _context.Schedules.FindAsync(id);
            if (schedule == null) return ApiResponse<bool>.Fail("Schedule not found.");

            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Schedule deleted.");

        }

        public async Task<ApiResponse<IEnumerable<ScheduleDto>>> GetAllSchedulesAsync()
        {
            var schedules = await _context.Schedules.AsNoTracking().ToListAsync();
            var result = _mapper.Map<IEnumerable<ScheduleDto>>(schedules);
            return ApiResponse<IEnumerable<ScheduleDto>>.Ok(result);
        }

        public async Task<ApiResponse<ScheduleDto>> GetScheduleByIdAsync(Guid id)
        {

            var schedule = await _context.Schedules
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);


            if (schedule == null)
            {
                return ApiResponse<ScheduleDto>.Fail(
                    "Schedule Not Found",
                    [$"No schedule was found with the ID: {id}"]
                );
            }

            var result = _mapper.Map<ScheduleDto>(schedule);
            return ApiResponse<ScheduleDto>.Ok(result, "Schedule retrieved successfully.");
        }

        public async Task<ApiResponse<IEnumerable<ScheduleDto>>> GetSchedulesByRouteIdAsync(Guid routeId)
        {
            var schedules = await _context.Schedules
            .Where(s => s.TransportID == routeId)
            .AsNoTracking()
            .ToListAsync();

            var result = _mapper.Map<IEnumerable<ScheduleDto>>(schedules);
            return ApiResponse<IEnumerable<ScheduleDto>>.Ok(result);
        }

        public async Task<ApiResponse<ScheduleDto>> UpdateScheduleAsync(Guid id, UpdateScheduleRequestDto request)
        {
            //  Fetch the existing schedule with its FleetAssignments
            var existingSchedule = await _context.Schedules
                .Include(s => s.Route)
                .Include(s => s.FleetAssignments) // Essential for releasing the bus
                .FirstOrDefaultAsync(s => s.Id == id);

            if (existingSchedule == null)
            {
                return ApiResponse<ScheduleDto>.Fail("Update Failed", ["Schedule not found."]);
            }

            // Ensure the new Route ID exists
            var routeExists = await _context.TransportRoutes.AnyAsync(r => r.Id == request.TransportID);
            if (!routeExists)
            {
                return ApiResponse<ScheduleDto>.Fail("Update Failed", [$"Route ID {request.TransportID} not found."]);
            }

            // If the status is changing to Inactive (1), release the associated Fleet
            if (request.Status == StatusType.Inactive && existingSchedule.Status != StatusType.Inactive)
            {
                var activeAssignment = existingSchedule.FleetAssignments?
                    .FirstOrDefault(fa => fa.ScheduleID == id);

                if (activeAssignment != null)
                {
                    var fleet = await _context.Fleets.FindAsync(activeAssignment.FleetID);
                    if (fleet != null)
                    {
                        fleet.Status = StatusType.Available; 
                        fleet.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }

            _mapper.Map(request, existingSchedule);
            existingSchedule.UpdatedAt = DateTime.UtcNow;

          
            try
            {
                await _context.SaveChangesAsync();
                var resultDto = _mapper.Map<ScheduleDto>(existingSchedule);
                return ApiResponse<ScheduleDto>.Ok(resultDto, "Schedule and Fleet status synchronized successfully.");
            }
            catch (Exception ex)
            {
                return ApiResponse<ScheduleDto>.Fail("Update Failed", [ex.Message]);
            }
        }
    }
}
