using System.IO;

namespace AddisEats.Api.Services.NotificationServices;

public class EmailTemplateRenderer
{
    private readonly IWebHostEnvironment _webHostEnvironment;

    public EmailTemplateRenderer(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }
     public async Task<string> RenderHtmlAsync(string templateName, Dictionary<string, string> values, CancellationToken ct)
    {
        var path = Path.Combine(_webHostEnvironment.ContentRootPath, "EmailTemplates", $"{templateName}.html");
        var Template = await File.ReadAllTextAsync(path, ct);
        foreach (var items in values)
        {
            //var safeValue = WebUtility.HtmlEncode(items.Value);
            Template = Template.Replace($"{{{{{items.Key}}}}}", items.Value);
        }
        return Template; 
    }
    public async Task<string> RenderTextAsync(string templateName, Dictionary<string, string> values, CancellationToken ct)
    {
        var path = Path.Combine(_webHostEnvironment.ContentRootPath, "EmailTemplates", $"{templateName}.txt");
        var Template = await File.ReadAllTextAsync(path, ct);
        foreach (var items in values)
        {
            //var safeValue = WebUtility.HtmlEncode(items.Value);
            Template = Template.Replace($"{{{{{items.Key}}}}}", items.Value);
        }
        return Template;
    }
}