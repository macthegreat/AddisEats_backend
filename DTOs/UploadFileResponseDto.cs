using AddisEats.Api.Models;

namespace AddisEats.Api.Services.FileServices;

public record UploadFileResponseDto(
    string FileName, 

    string FilePath
    );