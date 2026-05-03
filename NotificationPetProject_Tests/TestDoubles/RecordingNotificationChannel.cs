using NotificationPetProject.Channels;

namespace NotificationPetProject_Tests.TestDoubles;

public sealed class RecordingNotificationChannel(string type) : INotificationChannel
{
    public string Type => type;

    public List<string> Messages { get; } = [];

    public Task SendAsync(string message, CancellationToken cancellationToken = default)
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }
}
