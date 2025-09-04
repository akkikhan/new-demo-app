using ClaimDesk.API.Models;

namespace ClaimDesk.API.Services
{
    public interface INotificationService
    {
        Task<bool> SendEmailAsync(string recipient, string subject, string message, string? userId = null, int? claimId = null, string? module = null);
        Task<Notification> CreateNotificationAsync(Notification notification);
        Task<List<Notification>> GetUserNotificationsAsync(string userId, int page = 1, int pageSize = 50);
        Task<bool> MarkNotificationAsReadAsync(int notificationId);
        Task ProcessPendingNotificationsAsync();
    }
}
