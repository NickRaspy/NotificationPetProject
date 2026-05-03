namespace NotificationPetProject.Channels;

public sealed class PushNotificationChannel : INotificationChannel
{
    public string Type => NotificationChannelTypes.Push;

    public Task SendAsync(string message, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        Console.WriteLine($"{Type}:{message}");
        return Task.CompletedTask;
    }
}
