using AddisEats.Api.Models;

namespace AddisEats.Api.DTOs;

public record OrderDto(

    int Id,
    int MenuItemId,
    string CustomerName,
    string Orderlocation,
    string Status,
    int Quantity,
    decimal TotalAmount
);