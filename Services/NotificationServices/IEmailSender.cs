using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public interface IEmailSender
{
    Task<string> SendAsync(EmailMessage emailMessage, CancellationToken ct);
}