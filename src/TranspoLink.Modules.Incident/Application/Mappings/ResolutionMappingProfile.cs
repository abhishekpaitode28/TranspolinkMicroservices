using AutoMapper;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Domain.Enums;
using ResolutionEntity = TranspoLink.Modules.Incident.Domain.Entities.Resolution;

namespace TranspoLink.Modules.Incident.Application.Mappings;

public class ResolutionMappingProfile : Profile
{
	public ResolutionMappingProfile()
	{
		CreateMap<ResolutionEntity, ResolutionDto>();

		CreateMap<CreateResolutionDto, ResolutionEntity>()
			.ForMember(dest => dest.Status, opt => opt.MapFrom(_ => ResolutionStatus.Pending))
			.ForMember(dest => dest.Id, opt => opt.Ignore())
			.ForMember(dest => dest.IncidentId, opt => opt.Ignore())
			.ForMember(dest => dest.OfficerId, opt => opt.Ignore())
			.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.Incident, opt => opt.Ignore());

		CreateMap<UpdateResolutionDto, ResolutionEntity>()
			.ForMember(dest => dest.Id, opt => opt.Ignore())
			.ForMember(dest => dest.IncidentId, opt => opt.Ignore())
			.ForMember(dest => dest.OfficerId, opt => opt.Ignore())
			.ForMember(dest => dest.Status, opt => opt.Ignore())
			.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.Incident, opt => opt.Ignore());
	}
}