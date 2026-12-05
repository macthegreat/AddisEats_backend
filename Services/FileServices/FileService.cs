using AddisEats.Api.Models;

namespace AddisEats.Api.Services.FileServices;

public class FileService : IFileService
{
    private readonly string _UploadFolder;

    public FileService(IWebHostEnvironment environment)
    {
        _UploadFolder = Path.Combine(environment.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_UploadFolder);
    }
    public async Task SaveAsync(Stream content , string FileName, CancellationToken ct)
    {
        var FilePath = Path.Combine(_UploadFolder,FileName);
        await using var FileStream = new FileStream(FilePath, FileMode.Create, FileAccess.Write);
        await content.CopyToAsync(FileStream,ct);
    }

    public Task<Stream?> OpenAsync(string FileName, CancellationToken ct)
    {
        var filePath = Path.Combine(_UploadFolder, FileName);
        if(!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }
        Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

        return Task.FromResult<Stream?>(stream);
    }

}