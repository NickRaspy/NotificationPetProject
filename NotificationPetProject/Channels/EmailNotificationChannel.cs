namespace NotificationPetProject.Channels;

public sealed class EmailNotificationChannel : INotificationChannel
{
    public string Type => NotificationChannelTypes.Email;

    public Task SendAsync(string message, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        Console.WriteLine($"{Type}:{message}");
        return Task.CompletedTask;
    }
}
