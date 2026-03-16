using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Notification.Domain.Entities
{
    public class NotificationAlert : BaseEntity
    {
        public int NotificationID { get; set; }
        public int UserID { get; set; }
        public int EntityID { get; set; }
        public string Message { get; set; } = string.Empty;

        // Using the shared enum
        public StatusType Status { get; set; } = StatusType.Unread;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // If Category is still needed, use string (not enum), because shared enum does not contain categories
        public string Category { get; set; } = string.Empty;
    }
}
