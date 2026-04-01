using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Notification.Application.DTOs
{
    public class NotificationCreateDto
    {
        public Guid UserID { get; set; }
        public Guid EntityID { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public StatusType Status { get; set; } = StatusType.Unread;
    }
}