namespace NotificationPetProject.Channels;

public sealed class SmsNotificationChannel : INotificationChannel
{
    public string Type => NotificationChannelTypes.Sms;

    public Task SendAsync(string message, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        Console.WriteLine($"{Type}:{message}");
        return Task.CompletedTask;
    }
}
