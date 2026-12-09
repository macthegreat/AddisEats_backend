using AddisEats.Api.DTOs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Mappers;

public static class OrderMapper{
    public static OrderDto ToOrderDto(this Order order)
    {
        return new OrderDto(
           
            order.Id,
            order.MenuItemId,
            order.CustomerName,
            order.DeliveryAddress,
            order.Status,
            order.Quantity,
            order.TotalAmount

        );
    }
}