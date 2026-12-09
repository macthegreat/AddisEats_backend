using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using AddisEats.Api.Services.HubNotificationServices;
using AddisEats.Api.Hubs;
using AddisEats.Api.Services.OrderServices;

namespace AddisEats.Api.Hubs;
public class OrderHub : Hub
{
    public async Task Watch(int OrderId)
    {
        var groupName = $"Order_{OrderId}";

        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

    }
}