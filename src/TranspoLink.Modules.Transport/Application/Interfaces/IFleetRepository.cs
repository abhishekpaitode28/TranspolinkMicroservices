using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Interfaces
{
    public interface IFleetRepository
    {

      
        Task<ApiResponse<IEnumerable<FleetDto>>> GetFleets();

       
        Task<ApiResponse<FleetDto>> GetFleetById(Guid id);

        
        Task<ApiResponse<FleetDto>> AddFleet(CreateFleetRequestDto request);

      
        Task<ApiResponse<bool>> UpdateFleet(Guid id, UpdateFleetRequestDto request);

     
        Task<ApiResponse<bool>> DeleteFleet(Guid id);





    }
}
