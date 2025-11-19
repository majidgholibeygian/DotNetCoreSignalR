using Microsoft.AspNetCore.SignalR;
using WebApplication1.Interface;

namespace WebApplication1.Service
{
    // NotificationService.cs
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendNotificationAsync(string userId, string message)
        {
            //  await _hubContext.Clients.All.SendAsync("ReceiveNotification", message);
            //await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", message);
            await _hubContext.Clients.Group(userId).SendAsync("ReceiveNotification", message);
        }
    }
}
