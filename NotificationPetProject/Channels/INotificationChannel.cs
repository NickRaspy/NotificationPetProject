namespace NotificationPetProject.Channels;

public interface INotificationChannel
{
    string Type { get; }

    Task SendAsync(string message, CancellationToken cancellationToken = default);
}
