using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Interfaces
{
    public interface IFleetAssignmentRepository
    {
        // Links a vehicle to a schedule
        Task<ApiResponse<FleetAssignmentDto>> AssignVehicleAsync(CreateAssignmentRequestDto request);

        // Removes the link (Unassign)
        Task<ApiResponse<bool>> RemoveAssignmentAsync(Guid id);

        // Finds what vehicle is assigned to a specific trip
        Task<ApiResponse<FleetAssignmentDto>> GetAssignmentByScheduleIdAsync(Guid scheduleId);

        // Lists all trips assigned to a specific vehicle
        Task<ApiResponse<IEnumerable<FleetAssignmentDto>>> GetAssignmentsByFleetIdAsync(Guid fleetId);


      
        Task<ApiResponse<bool>> StartTripAsync(Guid assignmentId);
        Task<ApiResponse<bool>> CompleteTripAsync(Guid assignmentId);
        Task<ApiResponse<bool>> ReportDelayAsync(Guid assignmentId, int delayMinutes);
        Task<ApiResponse<IEnumerable<LiveFleetResponseDto>>> GetActiveFleetAsync();
    }
}
