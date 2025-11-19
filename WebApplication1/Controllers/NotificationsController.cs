using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dto;
using WebApplication1.Interface;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost]
        public async Task<IActionResult> SendNotification([FromBody] NotificationDto notification)
        {
            await _notificationService.SendNotificationAsync(notification.UserId, notification.Message);
            return Ok();
        }
    }

}
