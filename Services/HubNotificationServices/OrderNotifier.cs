using Microsoft.AspNetCore.SignalR;
using AddisEats.Api.Services.NotificationServices;
using AddisEats.Api.Hubs;
using AddisEats.Api.Services.HubNotificationServices;
using AddisEats.Api.Services.OrderServices;

namespace AddisEats.Api.Services.HubNotificationServices;


public class OrderNotifier 
{
    private readonly IHubContext<OrderHub> _hubContext;

    // Constructor that takes an IHubContext<OrderHub> as a dependency. This allows the OrderNotifier to send messages to clients connected to the OrderHub.
    public OrderNotifier(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }
    // This method is called when the order status changes. It notifies all clients that are watching the specific order about the status change.
    public async Task StatusChangedAsync(int orderId, string newStatus, CancellationToken cancellationToken = default)
    {
        // Create a group name based on the order ID
        var groupName = $"Order_{orderId}";
        // Create an anonymous object to represent the update
        var Update = new
        {
            OrderId = orderId,
            NewStatus = newStatus
        };
        // Notify all clients in the group about the status change
        await _hubContext.Clients.Group(groupName).SendAsync("OrderStatusChanged", Update, cancellationToken);
    }   
}

