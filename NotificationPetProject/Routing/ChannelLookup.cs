using NotificationPetProject.Channels;

namespace NotificationPetProject.Routing;

//для сверки каналов по типу
public sealed class ChannelLookup
{
    private readonly Dictionary<string, INotificationChannel> _channels;

    public ChannelLookup(IEnumerable<INotificationChannel> channels)
    {
        _channels = new Dictionary<string, INotificationChannel>(StringComparer.OrdinalIgnoreCase);
        foreach (var channel in channels)
        {
            //для избежания дубликатов
            if (!_channels.TryAdd(channel.Type, channel))
                throw new InvalidOperationException(
                    $"Duplicate notification channel registration for type '{channel.Type}'.");
        }
    }
    
    //получаем нужный канал
    public INotificationChannel? Resolve(string channelType) =>
        _channels.GetValueOrDefault(channelType.Trim());
}
