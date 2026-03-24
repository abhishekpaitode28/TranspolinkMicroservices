using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Application.Mappings
{
    public class ScheduleMappingProfile : Profile
    {
        public ScheduleMappingProfile()
        {
            CreateMap<Schedule, ScheduleDto>().ReverseMap();
                      

            CreateMap<CreateScheduleRequestDto, Schedule>();

            // Inside your MappingProfile Constructor
            CreateMap<UpdateScheduleRequestDto, Schedule>();
        }

    }
}
