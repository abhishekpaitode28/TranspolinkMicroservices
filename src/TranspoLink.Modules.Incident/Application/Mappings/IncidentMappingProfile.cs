using AutoMapper;
using FluentValidation;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Domain.Enums;
using IncidentEntity = TranspoLink.Modules.Incident.Domain.Entities.Incident;

namespace TranspoLink.Modules.Incident.Application.Mappings;

public class IncidentMappingProfile : Profile
{
	public IncidentMappingProfile()
	{
		CreateMap<IncidentEntity, IncidentDto>();

		CreateMap<CreateIncidentDto, IncidentEntity>()
			.ForMember(dest => dest.Status, opt => opt.MapFrom(_ => IncidentStatus.Open))
			.ForMember(dest => dest.Id, opt => opt.Ignore())
			.ForMember(dest => dest.ReporterId, opt => opt.Ignore())
			.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.Resolutions, opt => opt.Ignore());

		CreateMap<UpdateIncidentDto, IncidentEntity>()
			.ForMember(dest => dest.Id, opt => opt.Ignore())
			.ForMember(dest => dest.ReporterId, opt => opt.Ignore())
			.ForMember(dest => dest.Status, opt => opt.Ignore())
			.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
			.ForMember(dest => dest.Resolutions, opt => opt.Ignore());
	}
}
