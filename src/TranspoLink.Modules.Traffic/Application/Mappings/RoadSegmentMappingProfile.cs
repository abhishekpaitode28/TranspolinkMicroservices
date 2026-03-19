using AutoMapper;
using TranspoLink.Modules.Traffic.Application.DTOs;
using TranspoLink.Modules.Traffic.Domain.Entities;

namespace TranspoLink.Modules.Traffic.Application.Mappings
{
	public class RoadSegmentMappingProfile : Profile
	{
		public RoadSegmentMappingProfile()
		{
			CreateMap<RoadSegment, RoadSegmentDto>().ReverseMap();
			CreateMap<RoadSegment, RoadSegmentIdDto>().ReverseMap();
		}
	}
}