using NotificationPetProject.Channels;
using NotificationPetProject.Routing;

namespace NotificationPetProject.Services;

//сам сервис, регулирующий отправку уведомлений
public sealed class NotificationService(ChannelLookup lookup)
{
    //обычная отправка уведомления
    public Task SendNormalAsync(IReadOnlyCollection<string> userChannelTypes, string selectedChannelType, string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(userChannelTypes);
        ArgumentException.ThrowIfNullOrWhiteSpace(selectedChannelType);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        if (!UserHasType(userChannelTypes, selectedChannelType))
            throw new ArgumentException(null, nameof(selectedChannelType));

        var channel = lookup.Resolve(selectedChannelType);
        return channel is null
            ? throw new ArgumentException(null, nameof(selectedChannelType))
            : channel.SendAsync(message, cancellationToken);
    }
    
    //срочная отправка уведомления
    public async Task SendQuickAsync(IReadOnlyCollection<string> userChannelTypes, string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(userChannelTypes);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var sent = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var channelsToSend = userChannelTypes.Select(lookup.Resolve)
            .OfType<INotificationChannel>().Where(channel => sent.Add(channel.Type)).ToList();

        await Task.WhenAll(channelsToSend.Select(channel => channel.SendAsync(message, cancellationToken)));
    }
    
    //проверка на наличие нужного канала уведомления
    private static bool UserHasType(IReadOnlyCollection<string> userChannelTypes, string candidateType) =>
        userChannelTypes.Any(type => string.Equals(type, candidateType, StringComparison.OrdinalIgnoreCase));
}
