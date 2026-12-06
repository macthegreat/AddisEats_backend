using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.services.NotificationServices;

public interface IEmailSender
{
    Task<string> SendAsync(EmailMessage emailMessage, CancellationToken ct);
}