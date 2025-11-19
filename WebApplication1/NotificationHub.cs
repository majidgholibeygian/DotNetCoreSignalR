using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;

namespace WebApplication1
{
    public class NotificationHub : Hub
    {
        public async Task JoinGroup(string userId)
        {
            Console.WriteLine($"Adding connection {Context.ConnectionId} to group {userId}");
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

             
        }

        public async Task LeaveGroup(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
        }

        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            await base.OnDisconnectedAsync(exception);
        }
    }
}
