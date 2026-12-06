using AddisEats.Api.Models.Notifications;
using AddisEats.Api.Services.NotificationServices;

namespace AddisEats.Api.Services.NotificationServices;

public class OrderConfirmationEmailService
{
    private readonly IEmailSender _emailSender;
    private readonly EmailTemplateRenderer _emailTemplateRenderer;

    public OrderConfirmationEmailService(IEmailSender emailSender, EmailTemplateRenderer emailTemplateRenderer)
    {
        _emailSender = emailSender;
        _emailTemplateRenderer = emailTemplateRenderer;
    }

    public async Task<string> SendTestAsync( CancellationToken ct)
    {
        var CustomerName = "John Doe";
        var OrderNumber = "123456";
        var OrderDate = DateTime.UtcNow.ToString("MMMM dd, yyyy");
        var OrderTotal = "$99.99";
        var TimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        var LocalTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZone).ToString("MMMM dd, yyyy hh:mm tt");

        var values = new Dictionary<string, string>
        {
            { "CustomerName", CustomerName },
            { "OrderNumber", OrderNumber },
            { "OrderDate", OrderDate },
            { "OrderTotal", OrderTotal },
            { "LocalTime", LocalTime }
        };

        var htmlBody = await _emailTemplateRenderer.RenderHtmlAsync("OrderConfirmation", values, ct);
        var textBody = await _emailTemplateRenderer.RenderTextAsync("OrderConfirmation", values, ct);
        var message = new EmailMessage("alma@addiseats.com", "Order Confirmation", htmlBody, textBody);
        return await _emailSender.SendAsync(message, ct);
    }
}

// this file is for testing the email service, it will be removed in production