using AddisEats.Api.Models;

namespace AddisEats.Api.Services.FileServices;

public interface IFileService
{
    Task SaveAsync(Stream content , string FileName , CancellationToken ct);

    Task<Stream> OpenAsync(string FileName, CancellationToken ct);
}