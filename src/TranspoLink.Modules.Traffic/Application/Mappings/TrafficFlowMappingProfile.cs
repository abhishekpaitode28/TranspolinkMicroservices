using AutoMapper;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Domain.Entities;

namespace TranspoLink.Modules.Traffic.Application.Mappings
{
	public class TrafficFlowMappingProfile : Profile
	{
		public TrafficFlowMappingProfile()
		{
			CreateMap<TrafficFlowDto, TrafficFlow>().ReverseMap();
			CreateMap<TrafficFlowFilterDto, TrafficFlowDto>().ReverseMap();
			CreateMap<CreateTrafficFlowDto, TrafficFlow>().ReverseMap();
		}
	}
}
