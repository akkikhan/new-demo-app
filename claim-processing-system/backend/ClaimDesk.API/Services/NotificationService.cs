using Microsoft.EntityFrameworkCore;
using MailKit.Net.Smtp;
using MimeKit;
using ClaimDesk.API.Data;
using ClaimDesk.API.Models;

namespace ClaimDesk.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ClaimDeskDbContext _context;
        private readonly ILogger<NotificationService> _logger;
        private readonly IConfiguration _configuration;

        public NotificationService(ClaimDeskDbContext context, ILogger<NotificationService> logger, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string recipient, string subject, string message, string? userId = null, int? claimId = null, string? module = null)
        {
            try
            {
                // Create notification record
                var notification = new Notification
                {
                    Subject = subject,
                    Message = message,
                    Type = NotificationType.Email,
                    Status = NotificationStatus.Pending,
                    Recipient = recipient,
                    Module = module,
                    UserId = userId,
                    ClaimId = claimId,
                    CreatedAt = DateTime.UtcNow
                };

                await CreateNotificationAsync(notification);

                // Try to send immediately
                return await SendEmailNotificationAsync(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Recipient}", recipient);
                return false;
            }
        }

        public async Task<Notification> CreateNotificationAsync(Notification notification)
        {
            try
            {
                notification.CreatedAt = DateTime.UtcNow;
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
                return notification;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification");
                throw;
            }
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(string userId, int page = 1, int pageSize = 50)
        {
            try
            {
                return await _context.Notifications
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user notifications for UserId={UserId}", userId);
                return new List<Notification>();
            }
        }

        public async Task<bool> MarkNotificationAsReadAsync(int notificationId)
        {
            try
            {
                var notification = await _context.Notifications.FindAsync(notificationId);
                if (notification != null)
                {
                    notification.SentAt = DateTime.UtcNow;
                    notification.Status = NotificationStatus.Sent;
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification as read: NotificationId={NotificationId}", notificationId);
                return false;
            }
        }

        public async Task ProcessPendingNotificationsAsync()
        {
            try
            {
                var pendingNotifications = await _context.Notifications
                    .Where(n => n.Status == NotificationStatus.Pending && n.Type == NotificationType.Email)
                    .Where(n => n.RetryCount < 3) // Max 3 retry attempts
                    .Take(50) // Process in batches
                    .ToListAsync();

                foreach (var notification in pendingNotifications)
                {
                    await SendEmailNotificationAsync(notification);
                    await Task.Delay(100); // Small delay between emails
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing pending notifications");
            }
        }

        private async Task<bool> SendEmailNotificationAsync(Notification notification)
        {
            try
            {
                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var host = smtpSettings["Host"];
                var port = int.Parse(smtpSettings["Port"] ?? "587");
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var fromEmail = smtpSettings["FromEmail"];
                var fromName = smtpSettings["FromName"];

                if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    _logger.LogWarning("SMTP settings not configured. Marking notification as sent for demo purposes.");
                    notification.Status = NotificationStatus.Sent;
                    notification.SentAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                    return true;
                }

                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(fromName ?? "ClaimDesk System", fromEmail ?? username));
                email.To.Add(new MailboxAddress("", notification.Recipient));
                email.Subject = notification.Subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = FormatEmailBody(notification.Message),
                    TextBody = notification.Message
                };

                email.Body = bodyBuilder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(username, password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                // Update notification status
                notification.Status = NotificationStatus.Sent;
                notification.SentAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Email sent successfully to {Recipient}", notification.Recipient);
                return true;
            }
            catch (Exception ex)
            {
                notification.Status = NotificationStatus.Failed;
                notification.ErrorMessage = ex.Message;
                notification.RetryCount = (notification.RetryCount ?? 0) + 1;
                
                await _context.SaveChangesAsync();

                _logger.LogError(ex, "Failed to send email to {Recipient}. Retry count: {RetryCount}", 
                    notification.Recipient, notification.RetryCount);
                return false;
            }
        }

        private string FormatEmailBody(string message)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>ClaimDesk Notification</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 30px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; margin-bottom: 30px; }}
        .logo {{ font-size: 24px; font-weight: bold; color: #2196f3; }}
        .content {{ line-height: 1.6; color: #333; }}
        .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee; text-align: center; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <div class='logo'>ClaimDesk</div>
        </div>
        <div class='content'>
            {message.Replace(Environment.NewLine, "<br>")}
        </div>
        <div class='footer'>
            <p>This is an automated message from ClaimDesk System.<br>
            Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
