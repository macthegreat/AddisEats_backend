using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Services.HubNotificationServices;
using AddisEats.Api.Hubs;

namespace AddisEats.Api.Services.OrderServices;

public interface IOrderService
{
    List<Order> GetAllOrders (string OrderLocation , int page , int pageSize);

    Order? GetOrderById (int id);

    Result<Order> CreateNewOrder(CreateOrderDto createOrderDto);

    Task<Result<Order>> UpdateOrderStatus(int orderId, string newStatus);
    
}