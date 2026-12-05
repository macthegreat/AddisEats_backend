using AddisEats.Api.Services.FileServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using addisEats.Api.Models;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }
    [HttpPost()]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)] // Limit file size to 5 MB

    public async Task<IActionResult<UploadFileResponseDto>> UploadFile([FromForm] IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }
        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest("File size exceeds the limit of 5 MB.");
        }
        
       var extension = path.GetExtension(file.FileName).toLowerCase();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Invalid file type. Only image files are allowed.");
        }
        var allowedContentTypes = new[] { "image/jpeg", "image/png", "image/gif" };
        if (!allowedContentTypes.Contains(file.ContentType))
        {
            return BadRequest("Invalid file type. Only image files are allowed.");      
        }

        await using var stream = file.OpenReadStream();
        var header = new byte[12];
        var bytesRead = await stream.ReadAsync(header, 0, header.Length, ct);

        var validImage = extension switch
        {
            ".jpg" or ".jpeg" => header.Take(3).SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF }),
            ".png" => header.Take(8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".gif" => header.Take(6).SequenceEqual(new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 }) ||
                      header.Take(6).SequenceEqual(new byte[] { 0x47, 0x49, 0x46, 0x38, 0x37, 0x61 }),
            _ => false
        };
        
        if (!validImage)
        {
            return BadRequest("Invalid file content. The file does not match the expected image format.");
        }   

        var storedfileName = $"{Guid.NewGuid():N}{extension}";
        stream.Position = 0; // Reset the stream position to the beginning before saving
        await _fileService.SaveAsync(stream, storedfileName, ct); 

        var response = new UploadFileResponseDto
        {
            fileName = storedfileName,
        };

        return createdAtAction(nameof(UploadFile), new { fileName = storedfileName }, response);
}

      [HttpGet("{fileName}")]
    public async Task<IActionResult> GetFile(string fileName, CancellationToken ct)
        {
         var extension = Path.GetExtension(fileName).ToLower();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

        var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        if (!Guid.TryParseExact(nameWithoutExtension, "N", out _) || !allowedExtensions.Contains(extension))
        {
            return BadRequest("Invalid file name.");    
        }

        var stream = await _fileService.OpenAsync(fileName, ct);
            if (stream == null)
            {
                return NotFound();
            }

            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };

            response.Headers.CacheControl = "public, max-age=604800"; // Cache for 1 week
            return File(stream, contentType, fileName);
            
        }
}