List<INotificationService> notificationServices = new();
notificationServices.Add(new EmailNotificationService());
notificationServices.Add(new SmsNotificationService());
notificationServices.Add(new PushNotificationService());

string message = "Your order has been confirmed.";

foreach (INotificationService service in notificationServices)
{
    service.SendNotification(message);
}
