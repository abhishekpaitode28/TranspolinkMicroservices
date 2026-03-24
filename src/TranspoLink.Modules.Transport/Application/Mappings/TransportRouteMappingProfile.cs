using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TranspoLink.Modules.Transport.Application.DTOs;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Application.Mappings
{
    public class TransportRouteMappingProfile : Profile
    {
      public TransportRouteMappingProfile() 
      {
            CreateMap<TransportRoute, TransportRouteDto>().ReverseMap();

            CreateMap<CreateRouteRequestDto, TransportRoute>().ReverseMap();

        }
    }
}
