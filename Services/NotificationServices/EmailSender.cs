using AddisEats.Api.Models.Notifications;
using System.IO;

namespace AddisEats.Api.Services.NotificationServices;

public class EmailSender : IEmailSender
{
    private readonly string _outBoxFolder;

    public EmailSender(IWebHostEnvironment webHostEnvironment)
    {
        _outBoxFolder = Path.Combine(webHostEnvironment.ContentRootPath, "Outbox");
        Directory.CreateDirectory(_outBoxFolder);
    }

    public async Task<string> SendAsync(EmailMessage emailMessage, CancellationToken ct)
    {
        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}.eml";
        var filePath = Path.Combine(_outBoxFolder, fileName);

        const string boundary = "string_boundary";
        const string newLine = "\r\n";

        var plainTextBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(emailMessage.TextBody), Base64FormattingOptions.InsertLineBreaks);

        var htmlBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(emailMessage.HtmlBody), Base64FormattingOptions.InsertLineBreaks);

        var emailContent = string.Join(newLine,

            $"To: {emailMessage.To}",
            $"Subject: {emailMessage.Subject}",
            "MIME-Version: 1.0",
            $"Content-Type: multipart/alternative; boundary=\"{boundary}\"",
            "",
            $"--{boundary}",
            "Content-Type: text/plain; charset=\"utf-8\"",
            "Content-Transfer-Encoding: base64",
            "",
            plainTextBase64,
            $"--{boundary}",
            "Content-Type: text/html; charset=\"utf-8\"",
            "Content-Transfer-Encoding: base64",
            "",
            htmlBase64,
            $"--{boundary}--"
        );

        await File.WriteAllTextAsync(filePath, emailContent, new System.Text.UTF8Encoding(), ct);
        return filePath;
    }
}