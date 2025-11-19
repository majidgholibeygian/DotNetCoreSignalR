namespace WebApplication1.Interface
{
    public interface INotificationService
    {
        Task SendNotificationAsync(string userId, string message);
    }
}
