using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using WebApplication1.Dto;
using WebApplication1;

[ApiController]
[Route("api/test-notifications")]
public class NotificationTestController : ControllerBase
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationTestController(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    [HttpPost("send-to-user")]
    public async Task<string> SendToUser([FromBody] NotificationDto request)
    {
     //   await _hubContext.Clients.User(request.UserId).SendAsync("ReceiveNotification", request.Message);
        await _hubContext.Clients.Group(request.UserId).SendAsync("ReceiveNotification", request.Message);
        return "yes";
    }

    [HttpPost("send-to-group")]
    public async Task<IActionResult> SendToGroup([FromBody] NotificationDto request)
    {
        await _hubContext.Clients.Group(request.UserId)
            .SendAsync("ReceiveNotification", request.Message);
        return Ok();
    }
}