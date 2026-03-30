using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TranspoLink.SharedKernel.Interfaces.Reporting
{
    public interface INotificationDataProvider
    {
        // Category wise notifications count (Incident/Transport/Compliance)
        Task<int> GetNotificationCountByCategoryAsync(string category, DateTime from, DateTime to);

        // Total alerts sent today
        Task<int> GetTotalAlertsSentTodayAsync(string city);

        // Recent high-priority alerts for the dashboard feed
        Task<IEnumerable<NotificationSummary>> GetRecentAlertsAsync(string city, int count);
    }

    public class NotificationSummary
    {
        public string Message { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; } = string.Empty; // Sent/Failed/Pending
    }
}