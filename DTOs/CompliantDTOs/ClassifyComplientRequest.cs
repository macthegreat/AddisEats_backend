using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs.CompliantDTOs;

public class ComplentRequestDto
{
    [Required]
    [MinLength(10, ErrorMessage = "Complaint must be at least 10 characters long.")]
    [MaxLength(1000)]
    public string? Complaint { get; set; } = string.Empty;
}