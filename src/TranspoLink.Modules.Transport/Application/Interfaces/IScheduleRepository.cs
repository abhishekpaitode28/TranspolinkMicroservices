using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Interfaces
{
    public interface IScheduleRepository
    {


        Task<ApiResponse<ScheduleDto>> CreateScheduleAsync(CreateScheduleRequestDto request);
        Task<ApiResponse<IEnumerable<ScheduleDto>>> GetAllSchedulesAsync();
        Task<ApiResponse<IEnumerable<ScheduleDto>>> GetSchedulesByRouteIdAsync(Guid routeId);
        Task<ApiResponse<ScheduleDto>> GetScheduleByIdAsync(Guid id);
        Task<ApiResponse<bool>> DeleteScheduleAsync(Guid id);

        Task<ApiResponse<ScheduleDto>> UpdateScheduleAsync(Guid id, UpdateScheduleRequestDto request);


    }
}
