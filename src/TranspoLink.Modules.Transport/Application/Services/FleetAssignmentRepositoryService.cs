using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.Modules.Transport.Infrastructure.EF.Data;
using TranspoLink.SharedKernel.Enums;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Services
{
    public class FleetAssignmentRepositoryService : IFleetAssignmentRepository
    {
        private readonly TransportDbContext _context;
        private readonly IMapper _mapper;

        public FleetAssignmentRepositoryService(TransportDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<FleetAssignmentDto>> AssignVehicleAsync(CreateAssignmentRequestDto request)
        {

            var fleet = await _context.Fleets.FindAsync(request.FleetID);
            var schedule = await _context.Schedules.FindAsync(request.ScheduleID);

            if (fleet == null || schedule == null)
                return ApiResponse<FleetAssignmentDto>.Fail("Invalid ID", ["Fleet or Schedule ID does not exist."]);


            if (fleet.Status == StatusType.UnderMaintenance)
            {
                return ApiResponse<FleetAssignmentDto>.Fail("Safety Violation",
                    [$"Vehicle {fleet.Id} is currently Under Maintenance and cannot be assigned to a route."]);
            }
            // NEW SYNC CHECK: Is the vehicle actually Available?
            // We only allow assignment if status is Available (8).
            if (fleet.Status != StatusType.Available)
            {
                return ApiResponse<FleetAssignmentDto>.Fail("Vehicle Unavailable",
                    [$"This vehicle is currently {fleet.Status}. You can only assign 'Available' vehicles."]);
            }

            // Prevent Duplicate Assignment (Same bus, same trip)
            var exists = await _context.FleetAssignments
                .AnyAsync(a => a.FleetID == request.FleetID && a.ScheduleID == request.ScheduleID);

            if (exists)
                return ApiResponse<FleetAssignmentDto>.Fail("Conflict", ["This vehicle is already assigned to this schedule."]);

            //  Map and Save
            var assignment = _mapper.Map<FleetAssignment>(request);
            assignment.Id = Guid.NewGuid();
            assignment.CreatedAt = DateTime.UtcNow;

            _context.FleetAssignments.Add(assignment);

            // OPTIONAL: Update Schedule status to 'Pending' or 'OnTime' 
            // to show it now has a vehicle assigned.
            schedule.Status = StatusType.OnTime;

            await _context.SaveChangesAsync();

            //  Fetch with Includes for the DTO
            var resultEntity = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .Include(a => a.Schedule)
                    .ThenInclude(s => s.Route)
                .FirstOrDefaultAsync(a => a.Id == assignment.Id);

            return ApiResponse<FleetAssignmentDto>.Ok(_mapper.Map<FleetAssignmentDto>(resultEntity));
        }



        public async Task<ApiResponse<bool>> RemoveAssignmentAsync(Guid id)
        {
            // Fetch the assignment AND the fleet it's attached to
            var assignment = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (assignment == null) return ApiResponse<bool>.Fail("Not Found");

            // SYNC LOGIC: If we delete the assignment, make the bus Available again
            if (assignment.Fleet != null)
            {
                assignment.Fleet.Status = StatusType.Available; // Reset to 8
            }

            _context.FleetAssignments.Remove(assignment);
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Assignment removed and vehicle released.");
        }

        public async Task<ApiResponse<FleetAssignmentDto>> GetAssignmentByScheduleIdAsync(Guid scheduleId)
        {
            var assignment = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .Include(a => a.Schedule)
                    .ThenInclude(s => s.Route)
                .FirstOrDefaultAsync(a => a.ScheduleID == scheduleId);

            if (assignment == null) return ApiResponse<FleetAssignmentDto>.Fail("No assignment found.");

            return ApiResponse<FleetAssignmentDto>.Ok(_mapper.Map<FleetAssignmentDto>(assignment));
        }

        public async Task<ApiResponse<IEnumerable<FleetAssignmentDto>>> GetAssignmentsByFleetIdAsync(Guid fleetId)
        {
            var assignments = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .Include(a => a.Schedule)
                    .ThenInclude(s => s.Route)
                .Where(a => a.FleetID == fleetId)
                .ToListAsync();

            return ApiResponse<IEnumerable<FleetAssignmentDto>>.Ok(_mapper.Map<IEnumerable<FleetAssignmentDto>>(assignments));

        }

        public async Task<ApiResponse<bool>> StartTripAsync(Guid assignmentId)
        {
            // 1. Fetch assignment with its related entities
            var assignment = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .Include(a => a.Schedule)
                .FirstOrDefaultAsync(a => a.Id == assignmentId);

            if (assignment == null) return ApiResponse<bool>.Fail("Assignment not found.");
            if (assignment.Fleet == null || assignment.Schedule == null)
                return ApiResponse<bool>.Fail("Incomplete assignment data.");

            // 2. Business Rule: Cannot start a trip if vehicle is UnderMaintenance
            if (assignment.Fleet.Status == StatusType.UnderMaintenance)
                return ApiResponse<bool>.Fail("Safety Alert", ["Vehicle is under maintenance and cannot start a trip."]);

            // 3. Perform the "Flip"
            assignment.Fleet.Status = StatusType.InService; // From your Enum
            assignment.Schedule.Status = StatusType.Active; // From your Enum

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Trip started. Vehicle is now InService.");
        }

        public async Task<ApiResponse<bool>> CompleteTripAsync(Guid assignmentId)
        {
            var assignment = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .Include(a => a.Schedule)
                .FirstOrDefaultAsync(a => a.Id == assignmentId);

            if (assignment == null)
                return ApiResponse<bool>.Fail("Assignment not found.");

            // 1. Safety Check: Ensure the related entities actually exist before updating
            if (assignment.Fleet != null)
            {
                assignment.Fleet.Status = StatusType.Available; // Status 8
            }

            if (assignment.Schedule != null)
            {
                assignment.Schedule.Status = StatusType.Inactive; // Status 1

                // Optional: Record the exact moment it was completed
                assignment.Schedule.ArrivalTime = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, "Trip completed. Vehicle is now Available.");
        }

        public async Task<ApiResponse<bool>> ReportDelayAsync(Guid assignmentId, int delayMinutes)
        {
            // 1. Fetch the assignment with the Schedule included
            var assignment = await _context.FleetAssignments
                .Include(a => a.Schedule)
                .FirstOrDefaultAsync(a => a.Id == assignmentId);

            if (assignment == null || assignment.Schedule == null)
                return ApiResponse<bool>.Fail("Assignment or Schedule not found.");

            // 2. Business Rule: Only allow delays for 'Active' or 'OnTime' trips
            if (assignment.Schedule.Status == StatusType.Inactive)
                return ApiResponse<bool>.Fail("Cannot report delay on a completed or inactive trip.");

            // 3. Update Status to Delayed (Index 7 in your Enum)
            assignment.Schedule.Status = StatusType.Delayed;

            // 4. Update the ArrivalTime
            // We add the delay to the existing ArrivalTime
            assignment.Schedule.ArrivalTime = assignment.Schedule.ArrivalTime.AddMinutes(delayMinutes);

            await _context.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true, $"Delay of {delayMinutes} mins reported. New Arrival: {assignment.Schedule.ArrivalTime:t}");
        }

        public async Task<ApiResponse<IEnumerable<LiveFleetResponseDto>>> GetActiveFleetAsync()
        {
            var activeAssignments = await _context.FleetAssignments
                .Include(a => a.Fleet)
                .Include(a => a.Schedule)
                    .ThenInclude(s => s.Route)
                .Where(a => a.Fleet.Status == StatusType.InService)
                .OrderByDescending(a => a.Schedule.Status == StatusType.Delayed) // Show delays at the top!
                .ToListAsync();

            var result = activeAssignments.Select(a => new LiveFleetResponseDto
            {
                AssignmentId = a.Id,
                VehicleType = a.Fleet.VehicleType,
                RouteName = $"{a.Schedule.Route.StartPoint} to {a.Schedule.Route.Endpoint}",
                ScheduledArrival = a.Schedule.ArrivalTime,
                FleetStatus = a.Fleet.Status,
                TripStatus = a.Schedule.Status
            });

            return ApiResponse<IEnumerable<LiveFleetResponseDto>>.Ok(result);
        }
    }
}
