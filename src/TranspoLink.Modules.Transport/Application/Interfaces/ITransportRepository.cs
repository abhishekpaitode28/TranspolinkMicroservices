
using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.SharedKernel.Response;


namespace TranspoLink.Modules.Transport.Application.Interfaces
{
    public interface ITransportRepository
    {
        Task<ApiResponse<IEnumerable<TransportRouteDto>>> GetRoutesAsync();

        Task<ApiResponse<TransportRouteDto>> GetRouteByIdAsync(Guid id);

        Task<ApiResponse<TransportRouteDto>> AddRouteAsync(CreateRouteRequestDto route);

        Task<ApiResponse<bool>> DeleteRouteAsync(Guid id);

        Task<ApiResponse<TransportRouteDto>> UpdateRouteAsync(Guid id, UpdateRouteRequestDto route);
    }

}