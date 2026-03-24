using AutoMapper;
using TranspoLink.Modules.Reporting.Application.DTOs;
using TranspoLink.Modules.Reporting.Domain.Entities;

namespace TranspoLink.Modules.Reporting.Application.Mappings;

public class ReportingMappingProfile : Profile
{
    public ReportingMappingProfile()
    {
        CreateMap<Report, ReportDto>().ReverseMap();
    }
}