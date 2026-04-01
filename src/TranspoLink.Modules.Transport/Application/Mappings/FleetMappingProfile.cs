using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Application.Mappings
{
    public class FleetMappingProfile : Profile
    {
        public FleetMappingProfile()
        {
            CreateMap<Fleet, FleetDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

           
            CreateMap<CreateFleetRequestDto, Fleet>();
            CreateMap<UpdateFleetRequestDto, Fleet>();
        }


    }
}
