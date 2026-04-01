using TranspoLink.Modules.Notification.Application.DTOs;
using TranspoLink.Modules.Notification.Domain.Entities;

namespace TranspoLink.Modules.Notification.Application.Interfaces
{
    public interface INotificationService
    {
        Task<List<NotificationReadDto>> GetAsync(NotificationQueryParameters qp, CancellationToken ct = default);
        Task<NotificationReadDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<NotificationReadDto> CreateAsync(NotificationCreateDto dto, CancellationToken ct = default);
        Task<bool> UpdateAsync(Guid id, NotificationUpdateDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
        Task<bool> MarkAsReadAsync(Guid id, CancellationToken ct = default);
        Task<NotificationAlert> CreateNotificationAsync(NotificationRequestDto request, CancellationToken ct = default);
    }
}