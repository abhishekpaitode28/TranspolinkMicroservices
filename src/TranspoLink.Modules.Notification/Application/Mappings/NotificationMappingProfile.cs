using AutoMapper;
using TranspoLink.Modules.Notification.Application.DTOs;
using TranspoLink.Modules.Notification.Domain.Entities;

namespace TranspoLink.Modules.Notification.Application.Mappings
{
    public class NotificationMappingProfile : Profile
    {
        public NotificationMappingProfile()
        {
            // CREATE
            CreateMap<NotificationCreateDto, NotificationAlert>()
                .ForMember(d => d.NotificationID, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(d => d.CreatedDate, opt => opt.MapFrom(_ => DateTime.UtcNow));

            // UPDATE — only Message, Category, Status can change
            CreateMap<NotificationUpdateDto, NotificationAlert>()
                .ForMember(d => d.NotificationID, opt => opt.Ignore())
                .ForMember(d => d.UserID, opt => opt.Ignore())
                .ForMember(d => d.EntityID, opt => opt.Ignore())
                .ForMember(d => d.CreatedDate, opt => opt.Ignore());

            // READ — Status enum must be converted to string
            CreateMap<NotificationAlert, NotificationReadDto>()
                .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
        }
    }
}