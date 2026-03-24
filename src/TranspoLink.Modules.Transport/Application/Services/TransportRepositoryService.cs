using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.Modules.Transport.Application.Mappings;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.Modules.Transport.Infrastructure.EF.Data;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Transport.Application.Services
{
    public class TransportRepositoryService : ITransportRepository
    {
        private readonly TransportDbContext _context;
        private readonly IMapper _mapper;

        public TransportRepositoryService(TransportDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<TransportRouteDto>> AddRouteAsync(CreateRouteRequestDto request)
        {
            var entity = _mapper.Map<TransportRoute>(request);

            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;

            _context.TransportRoutes.Add(entity);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<TransportRouteDto>(entity);
            return ApiResponse<TransportRouteDto>.Ok(result, "Route created successfully.");

        }

        public async Task<ApiResponse<bool>> DeleteRouteAsync(Guid id)
        {
            // 1. Find the route
            var route = await _context.TransportRoutes.FindAsync(id);

            // 2. If it doesn't exist, return a 404-style failure
            if (route == null)
            {
                return ApiResponse<bool>.Fail(
                    "Delete failed",
                    new List<string> { $"Transport route with ID {id} was not found." }
                );
            }

            // 3. Remove the route
            // Because of your Cascade configuration, EF/SQL handles the Schedules automatically
            _context.TransportRoutes.Remove(route);
            await _context.SaveChangesAsync();

            // 4. Return success
            return ApiResponse<bool>.Ok(true, "Transport route and its associated schedules were deleted successfully.");
        }

        public async Task<ApiResponse<TransportRouteDto>> GetRouteByIdAsync(Guid id)
        {
            var route = await _context.TransportRoutes
            .Include(r => r.Schedules) // This is the "Magic" line
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
            if (route == null)
            {
                return ApiResponse<TransportRouteDto>.Fail(
                    "Transport route not found.",
                    new List<string> { $"No route exists with ID: {id}" }
                );
            }

            var mappedData = _mapper.Map<TransportRouteDto>(route);

            // 4. Return the successful wrapped response
            return ApiResponse<TransportRouteDto>.Ok(
                mappedData,
                "Transport route retrieved successfully."
            );



        }

        public async Task<ApiResponse<IEnumerable<TransportRouteDto>>> GetRoutesAsync()
        {
            var routes = await _context.TransportRoutes.ToListAsync();

            // 1. Map the entities to DTOs
            var mappedData = _mapper.Map<IEnumerable<TransportRouteDto>>(routes);

            // 2. Wrap the mapped data in your ApiResponse envelope
            return ApiResponse<IEnumerable<TransportRouteDto>>.Ok(
                mappedData,
                "Transport routes retrieved successfully."
            );

        }

        public async Task<ApiResponse<TransportRouteDto>> UpdateRouteAsync(Guid id, UpdateRouteRequestDto request)
        {
            var existingRoute = await _context.TransportRoutes.FindAsync(id);

            if (existingRoute == null)
            {
                return ApiResponse<TransportRouteDto>.Fail(
                    "Update failed",
                    [$"Transport route with ID {id} was not found."]
                );
            }


            existingRoute.Type = request.Type;
            existingRoute.StartPoint = request.StartPoint;
            existingRoute.Endpoint = request.Endpoint;
            existingRoute.Status = request.Status;

           

            
            _context.TransportRoutes.Update(existingRoute);
            await _context.SaveChangesAsync();

            
            var updatedDto = _mapper.Map<TransportRouteDto>(existingRoute);

            return ApiResponse<TransportRouteDto>.Ok(updatedDto, "Route updated successfully.");


        }
    }
}
