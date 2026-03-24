using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Application.Mappings
{
    public class FleetAssignmentMappingProfile : Profile
    {
        public FleetAssignmentMappingProfile()
        {
          
            CreateMap<FleetAssignment, FleetAssignmentDto>()
                .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src =>
                    src.Fleet != null ? src.Fleet.VehicleType : "N/A"))

                .ForMember(dest => dest.DepartureTime, opt => opt.MapFrom(src =>
                    src.Schedule != null ? src.Schedule.DepartureTime : default))

                .ForMember(dest => dest.RouteName, opt => opt.MapFrom(src =>
                    (src.Schedule != null && src.Schedule.Route != null)
                    ? $"{src.Schedule.Route.StartPoint} to {src.Schedule.Route.Endpoint}"
                    : "Unknown Route"));


            CreateMap<CreateAssignmentRequestDto, FleetAssignment>();
        }
    }
}
