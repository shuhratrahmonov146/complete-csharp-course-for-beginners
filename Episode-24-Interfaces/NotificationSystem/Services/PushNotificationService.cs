public class PushNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Push notification sent: {message}");
    }
}
